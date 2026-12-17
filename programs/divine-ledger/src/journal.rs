use super::*;
use ephemeral_rollups_sdk::{
    anchor::{commit, delegate},
    cpi::DelegateConfig,
    ephem::{FoldableIntentBuilder, MagicIntentBundleBuilder},
};
use solana_sha256_hasher::hashv;

pub const DEVNET_US: Pubkey = pubkey!("MUS3hc9TCw4cGC12vHNoYcCGzJG1txjgQLZWVoeNHNd");

#[account]
#[derive(InitSpace)]
pub struct Journal {
    pub room: Pubkey,
    pub simulated: bool,
    pub validator: Pubkey,
    pub sequence: u32,
    pub root: [u8; 32],
    pub index: u32,
    pub sealed: bool,
}

#[derive(AnchorSerialize, AnchorDeserialize, Clone)]
pub struct EventRow {
    pub id: String,
    pub digest: [u8; 32],
}

#[event]
pub struct Recorded {
    pub sequence: u32,
    pub id: String,
    pub digest: [u8; 32],
    pub root: [u8; 32],
}

pub fn initial(id: &[u8; 32], simulated: bool) -> [u8; 32] {
    hashv(&[b"divine:journal:v1", id, &[u8::from(simulated)]]).to_bytes()
}

impl Journal {
    pub fn append(&mut self, start: u32, previous: [u8; 32], rows: &[EventRow]) -> Result<()> {
        require!(!self.sealed, Fault::AlreadyClosed);
        require!(
            start == self.sequence && previous == self.root && !rows.is_empty() && rows.len() <= 4,
            Fault::WrongSequence
        );
        for row in rows {
            let id = row.id.as_bytes();
            require!(!id.is_empty() && id.len() <= 180, Fault::InvalidProof);
            self.sequence = self.sequence.checked_add(1).ok_or(Fault::WrongSequence)?;
            self.root = hashv(&[
                &self.root,
                &self.sequence.to_le_bytes(),
                &(id.len() as u32).to_le_bytes(),
                id,
                &row.digest,
            ])
            .to_bytes();
            emit!(Recorded {
                sequence: self.sequence,
                id: row.id.clone(),
                digest: row.digest,
                root: self.root
            });
        }
        Ok(())
    }
}

#[delegate]
#[derive(Accounts)]
pub struct DelegateRoom<'info> {
    #[account(mut,address=TREASURY)]
    pub authority: Signer<'info>,
    #[account(mut,seeds=[b"match",room.id.as_ref()],bump)]
    pub room: Account<'info, Room>,
    /// CHECK: Canonical room journal created in open_room. The SDK switches the account owner.
    #[account(mut,del,seeds=[b"ledger",room.key().as_ref()],bump,owner=crate::ID)]
    pub log: UncheckedAccount<'info>,
}

pub fn delegate_room(ctx: Context<DelegateRoom>) -> Result<()> {
    let a = ctx.accounts;
    require!(!a.room.delegated && !a.room.closed, Fault::AlreadyClosed);
    require!(a.room.validator == DEVNET_US, Fault::BadValidator);
    a.room.delegated = true;
    a.delegate_log(
        &a.authority,
        &[b"ledger", a.room.key().as_ref()],
        DelegateConfig {
            validator: Some(a.room.validator),
            ..Default::default()
        },
    )?;
    Ok(())
}

#[derive(Accounts)]
pub struct WriteEvents<'info> {
    #[account(address=TREASURY)]
    pub authority: Signer<'info>,
    #[account(mut,seeds=[b"ledger",log.room.as_ref()],bump)]
    pub log: Account<'info, Journal>,
    // The native Magic program exists only on the selected ER.
    pub magic_program: Program<'info, ephemeral_rollups_sdk::anchor::MagicProgram>,
}

#[commit]
#[derive(Accounts)]
pub struct Checkpoint<'info> {
    #[account(address=TREASURY)]
    pub authority: Signer<'info>,
    #[account(mut,seeds=[b"ledger",log.room.as_ref()],bump)]
    pub log: Account<'info, Journal>,
    /// CHECK: Canonical validator fee vault, validated again by Magic.
    #[account(mut,seeds=[b"magic-fee-vault",log.validator.as_ref()],bump,seeds::program=ephemeral_rollups_sdk::id())]
    pub vault: UncheckedAccount<'info>,
}

pub fn commit_log(
    ctx: Context<Checkpoint>,
    sequence: u32,
    root: [u8; 32],
    index: u32,
    finish: bool,
) -> Result<()> {
    let a = ctx.accounts;
    let log = &mut a.log;
    require!(
        !log.sealed && log.sequence == sequence && log.root == root,
        Fault::InvalidProof
    );
    require!(
        index == log.index.checked_add(1).ok_or(Fault::WrongSequence)?,
        Fault::WrongSequence
    );
    log.index = index;
    log.sealed = finish;
    log.exit(&crate::ID)?;
    let state = log.to_account_info();
    let builder = MagicIntentBundleBuilder::new(
        state.clone(),
        a.magic_context.to_account_info(),
        a.magic_program.to_account_info(),
    )
    .magic_fee_vault(a.vault.to_account_info());
    let signer: &[&[u8]] = &[b"ledger", log.room.as_ref(), &[ctx.bumps.log]];
    if finish {
        builder
            .commit_and_undelegate(&[state])
            .build_and_invoke_signed(&[signer])?;
    } else {
        builder
            .commit(&[state])
            .build_and_invoke_signed(&[signer])?;
    }
    Ok(())
}
