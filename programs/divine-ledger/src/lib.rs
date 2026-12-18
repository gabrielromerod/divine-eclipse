#![allow(unexpected_cfgs)]

use anchor_lang::prelude::*;
use ephemeral_rollups_sdk::anchor::ephemeral;
mod journal;
mod seats;
mod settlement;
use journal::*;
use seats::*;
use settlement::*;

declare_id!("A3QVtTVCg1dSbuVbbWqeQu2prb7viU2XUoAQjLXV42v9");

// The server custody address. Only the public key is part of this Devnet build.
pub const TREASURY: Pubkey = pubkey!("C6sL4cbD5tXUfVk1mzc7ry6HeTQwQkbUMx2pQGcDQGf9");
pub const USDC: Pubkey = pubkey!("4zMMC9srt5Ri5X14GAgXhaHii3GnPAEERYPJgZJDncDU");

#[ephemeral]
#[program]
pub mod divine_ledger {
    use super::*;

    pub fn open_room(
        ctx: Context<OpenRoom>,
        id: [u8; 32],
        simulated: bool,
        players: [Pubkey; 4],
        validator: Pubkey,
    ) -> Result<()> {
        seats::open(ctx, id, simulated, players, validator)
    }

    pub fn deposit(ctx: Context<Deposit>, seat: u8, amount: u64, until: i64) -> Result<()> {
        seats::collect(ctx, seat, amount, until)
    }

    pub fn delegate_room(ctx: Context<DelegateRoom>) -> Result<()> {
        journal::delegate_room(ctx)
    }

    pub fn write_events(
        ctx: Context<WriteEvents>,
        start: u32,
        previous: [u8; 32],
        rows: Vec<EventRow>,
    ) -> Result<()> {
        ctx.accounts.log.append(start, previous, &rows)
    }

    pub fn checkpoint(
        ctx: Context<Checkpoint>,
        sequence: u32,
        root: [u8; 32],
        index: u32,
        finish: bool,
    ) -> Result<()> {
        journal::commit_log(ctx, sequence, root, index, finish)
    }

    pub fn settle(
        ctx: Context<Settle>,
        sequence: u32,
        root: [u8; 32],
        amounts: [u64; 4],
        reserve: u64,
        cancelled: bool,
    ) -> Result<()> {
        settlement::pay(ctx, sequence, root, amounts, reserve, cancelled)
    }

    pub fn attest_simulation(
        ctx: Context<Attest>,
        sequence: u32,
        root: [u8; 32],
        cancelled: bool,
    ) -> Result<()> {
        require!(ctx.accounts.room.simulated, Fault::WrongMode);
        ctx.accounts
            .room
            .close_out(&ctx.accounts.log, sequence, root, [0; 4], 0, cancelled)?;
        settlement::refund_fee_buffer(&ctx.accounts.log, &ctx.accounts.authority)
    }
}

#[error_code]
pub enum Fault {
    InvalidRoster,
    WrongMode,
    WrongSeat,
    DuplicatePayment,
    BadAmount,
    TicketExpired,
    WrongSequence,
    AlreadyClosed,
    BadValidator,
    InvalidProof,
    Unbalanced,
    InvalidDestination,
}

#[cfg(test)]
mod tests;
