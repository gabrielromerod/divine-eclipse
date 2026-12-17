use super::*;
use anchor_spl::{
    associated_token::get_associated_token_address,
    token::{self, Mint, Token, TokenAccount, TransferChecked},
};

impl Room {
    pub fn close_out(
        &mut self,
        log: &Journal,
        sequence: u32,
        root: [u8; 32],
        amounts: [u64; 4],
        reserve: u64,
        cancelled: bool,
    ) -> Result<()> {
        require!(
            !self.closed && self.delegated && log.sealed,
            Fault::AlreadyClosed
        );
        require!(
            log.root == root
                && log.sequence == sequence
                && log.simulated == self.simulated
                && log.validator == self.validator
                && (sequence > 0 || cancelled),
            Fault::InvalidProof
        );
        // One atomic distribution. An unsettled cancellation owes each exact receipt.
        require!(
            !cancelled || (reserve == 0 && amounts == self.received),
            Fault::Unbalanced
        );
        let mut total = reserve;
        for (seat, amount) in amounts.iter().enumerate() {
            require!(self.received[seat] > 0 || *amount == 0, Fault::WrongSeat);
            require!(
                self.simulated || self.received[seat] > 0 || cancelled,
                Fault::WrongSeat
            );
            total = total.checked_add(*amount).ok_or(Fault::BadAmount)?;
        }
        require!(
            total == self.received.iter().sum::<u64>(),
            Fault::Unbalanced
        );
        self.amounts = amounts;
        self.reserve = reserve;
        self.root = root;
        self.cancelled = cancelled;
        self.closed = true;
        Ok(())
    }
}

#[derive(Accounts)]
pub struct Attest<'info> {
    #[account(mut,address=TREASURY)]
    pub authority: Signer<'info>,
    #[account(mut,seeds=[b"match",room.id.as_ref()],bump)]
    pub room: Account<'info, Room>,
    #[account(mut,seeds=[b"ledger",room.key().as_ref()],bump,has_one=room)]
    pub log: Account<'info, Journal>,
}

#[derive(Accounts)]
pub struct Settle<'info> {
    #[account(mut,address=TREASURY)]
    pub authority: Signer<'info>,
    #[account(mut,seeds=[b"match",room.id.as_ref()],bump)]
    pub room: Account<'info, Room>,
    // Anchor checks program ownership. A delegated base account cannot pass this check.
    #[account(mut,seeds=[b"ledger",room.key().as_ref()],bump,has_one=room)]
    pub log: Account<'info, Journal>,
    #[account(address=USDC,constraint=mint.decimals==6)]
    pub mint: Account<'info, Mint>,
    #[account(mut,associated_token::mint=mint,associated_token::authority=authority)]
    pub vault: Account<'info, TokenAccount>,
    pub token_program: Program<'info, Token>,
    /// CHECK: pay checks all four canonical ATAs. An unpaid seat may lack an account.
    #[account(mut)]
    pub seat0: UncheckedAccount<'info>,
    /// CHECK: See seat0.
    #[account(mut)]
    pub seat1: UncheckedAccount<'info>,
    /// CHECK: See seat0.
    #[account(mut)]
    pub seat2: UncheckedAccount<'info>,
    /// CHECK: See seat0.
    #[account(mut)]
    pub seat3: UncheckedAccount<'info>,
}

pub fn pay(
    ctx: Context<Settle>,
    sequence: u32,
    root: [u8; 32],
    amounts: [u64; 4],
    reserve: u64,
    cancelled: bool,
) -> Result<()> {
    let a = ctx.accounts;
    require!(!a.room.simulated, Fault::WrongMode);
    a.room
        .close_out(&a.log, sequence, root, amounts, reserve, cancelled)?;
    for (i, dest) in [&a.seat0, &a.seat1, &a.seat2, &a.seat3].iter().enumerate() {
        let player = a.room.players[i];
        require_keys_eq!(
            dest.key(),
            get_associated_token_address(&player, &USDC),
            Fault::InvalidDestination
        );
        if amounts[i] == 0 {
            continue;
        }
        require_keys_eq!(*dest.owner, token::ID, Fault::InvalidDestination);
        let ata = TokenAccount::try_deserialize(&mut &dest.try_borrow_data()?[..])?;
        require!(
            ata.owner == player && ata.mint == USDC,
            Fault::InvalidDestination
        );
        token::transfer_checked(
            CpiContext::new(
                a.token_program.key(),
                TransferChecked {
                    from: a.vault.to_account_info(),
                    mint: a.mint.to_account_info(),
                    to: dest.to_account_info(),
                    authority: a.authority.to_account_info(),
                },
            ),
            amounts[i],
            6,
        )?;
    }
    refund_fee_buffer(&a.log, &a.authority)
}

// Leave a readable proof and recover the unused ER fee allowance for the next room.
pub fn refund_fee_buffer(log: &Account<Journal>, authority: &Signer) -> Result<()> {
    let rent = Rent::get()?.minimum_balance(8 + Journal::INIT_SPACE);
    let extra = log.get_lamports().saturating_sub(rent);
    if extra > 0 {
        log.sub_lamports(extra)?;
        authority.add_lamports(extra)?;
    }
    Ok(())
}
