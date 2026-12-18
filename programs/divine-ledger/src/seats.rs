use super::*;
use anchor_spl::token::{self, Mint, Token, TokenAccount, TransferChecked};

#[account]
#[derive(InitSpace)]
pub struct Room {
    pub id: [u8; 32],
    pub simulated: bool,
    pub players: [Pubkey; 4],
    pub received: [u64; 4],
    pub validator: Pubkey,
    pub delegated: bool,
    pub closed: bool,
    pub cancelled: bool,
    pub amounts: [u64; 4],
    pub reserve: u64,
    pub root: [u8; 32],
}

impl Room {
    pub fn receipt(
        &mut self,
        seat: usize,
        player: Pubkey,
        amount: u64,
        now: i64,
        until: i64,
    ) -> Result<()> {
        require!(!self.simulated, Fault::WrongMode);
        require!(!self.delegated && !self.closed, Fault::AlreadyClosed);
        require!(seat < 4 && self.players[seat] == player, Fault::WrongSeat);
        require!(self.received[seat] == 0, Fault::DuplicatePayment);
        require!(now <= until, Fault::TicketExpired);
        require!(
            (2_000_000..=17_000_000).contains(&amount)
                && amount % 1_000_000 == 0
                && !matches!(amount, 14_000_000 | 16_000_000),
            Fault::BadAmount
        );
        self.received[seat] = amount;
        Ok(())
    }
}

#[derive(Accounts)]
#[instruction(id: [u8;32])]
pub struct OpenRoom<'info> {
    #[account(mut, address=TREASURY)]
    pub authority: Signer<'info>,
    #[account(init, payer=authority, space=8+Room::INIT_SPACE, seeds=[b"match", id.as_ref()], bump)]
    pub room: Box<Account<'info, Room>>,
    #[account(init, payer=authority, space=8+Journal::INIT_SPACE, seeds=[b"ledger", room.key().as_ref()], bump)]
    pub log: Box<Account<'info, Journal>>,
    pub system_program: Program<'info, System>,
}

pub fn open(
    ctx: Context<OpenRoom>,
    id: [u8; 32],
    simulated: bool,
    players: [Pubkey; 4],
    validator: Pubkey,
) -> Result<()> {
    require!(
        id != [0; 32] && validator == journal::DEVNET_US,
        Fault::BadValidator
    );
    for (i, player) in players.iter().enumerate() {
        require!(
            *player != TREASURY && *player != Pubkey::default() && !players[..i].contains(player),
            Fault::InvalidRoster
        );
    }
    let r = &mut ctx.accounts.room;
    r.id = id;
    r.simulated = simulated;
    r.players = players;
    r.validator = validator;
    let log = &mut ctx.accounts.log;
    log.room = r.key();
    log.simulated = simulated;
    log.validator = validator;
    log.root = journal::initial(&id, simulated);
    Ok(())
}

// The server countersigns one immutable quote. The player alone signs for their ATA.
// The receipt and checked token CPI succeed or roll back together.
#[derive(Accounts)]
pub struct Deposit<'info> {
    pub player: Signer<'info>,
    #[account(address=TREASURY)]
    pub authority: Signer<'info>,
    #[account(mut, seeds=[b"match",room.id.as_ref()],bump)]
    pub room: Account<'info, Room>,
    #[account(address=USDC, constraint=mint.decimals==6)]
    pub mint: Account<'info, Mint>,
    #[account(mut, associated_token::mint=mint, associated_token::authority=player)]
    pub source: Account<'info, TokenAccount>,
    #[account(mut, associated_token::mint=mint, associated_token::authority=authority)]
    pub vault: Account<'info, TokenAccount>,
    pub token_program: Program<'info, Token>,
}

pub fn collect(ctx: Context<Deposit>, seat: u8, amount: u64, until: i64) -> Result<()> {
    let a = ctx.accounts;
    a.room.receipt(
        seat as usize,
        a.player.key(),
        amount,
        Clock::get()?.unix_timestamp,
        until,
    )?;
    token::transfer_checked(
        CpiContext::new(
            a.token_program.key(),
            TransferChecked {
                from: a.source.to_account_info(),
                mint: a.mint.to_account_info(),
                to: a.vault.to_account_info(),
                authority: a.player.to_account_info(),
            },
        ),
        amount,
        6,
    )
}
