//! Offline LiteSVM receiver for one CPI shape. Never deploy this test program.
//! This validates the SDK request and observes journal writes at the moment of
//! invocation. It cannot simulate a validator, charge a fee, or schedule work.
#![allow(unexpected_cfgs)]

use magicblock_magic_program_api::{
    args::{CommitAndUndelegateArgs, CommitTypeArgs, UndelegateTypeArgs},
    instruction::MagicBlockInstruction,
};
use solana_program::{
    account_info::AccountInfo, entrypoint, entrypoint::ProgramResult, program_error::ProgramError,
    pubkey, pubkey::Pubkey,
};

entrypoint!(receive);

fn receive(id: &Pubkey, accounts: &[AccountInfo], data: &[u8]) -> ProgramResult {
    let bad = ProgramError::InvalidInstructionData;
    let [journal, context, fee] = accounts else {
        return Err(ProgramError::NotEnoughAccountKeys);
    };
    if id.to_bytes() != magicblock_magic_program_api::id().to_bytes()
        || context.key.to_bytes() != magicblock_magic_program_api::MAGIC_CONTEXT_PUBKEY.to_bytes()
        || context.owner != id
        || !journal.is_signer
        || !accounts.iter().all(|a| a.is_writable)
        || context.is_signer
        || fee.is_signer
    {
        return Err(ProgramError::InvalidAccountData);
    }
    let state = journal.try_borrow_data()?;
    if state.len() != 114 || context.data_len() != 41 {
        return Err(ProgramError::InvalidAccountData);
    }
    let dlp = pubkey!("DELeGGvXpWV2fqJUhqcF5ZSYMS4JTLjteaAMARRSaeSh");
    let (vault, _) = Pubkey::find_program_address(&[b"magic-fee-vault", &state[41..73]], &dlp);
    if *fee.key != vault {
        return Err(ProgramError::InvalidSeeds);
    }
    let ix: MagicBlockInstruction = bincode::deserialize(data).map_err(|_| bad.clone())?;
    if bincode::serialize(&ix).map_err(|_| bad.clone())? != data {
        return Err(bad);
    }
    let MagicBlockInstruction::ScheduleIntentBundle(bundle) = ix else {
        return Err(bad);
    };
    if bundle.commit_finalize.is_some()
        || bundle.commit_finalize_and_undelegate.is_some()
        || !bundle.standalone_actions.is_empty()
    {
        return Err(bad);
    }
    let (indices, finish) = match (bundle.commit, bundle.commit_and_undelegate) {
        (Some(CommitTypeArgs::Standalone(v)), None) => (v, 0),
        (
            None,
            Some(CommitAndUndelegateArgs {
                commit_type: CommitTypeArgs::Standalone(v),
                undelegate_type: UndelegateTypeArgs::Standalone,
            }),
        ) => (v, 1),
        _ => return Err(bad),
    };
    if indices.as_slice() != [0] || state[113] != finish {
        return Err(bad);
    }
    context
        .try_borrow_mut_data()?
        .copy_from_slice(&state[73..114]);
    Ok(())
}
