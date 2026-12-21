# Global profiles and the San Francisco demo

## Context

The public hackathon player needs worldwide profile choices and separate simulated and wallet queues. The previous list offered 21 countries and Other.

## Decision

Use the 249 ISO 3166-1 alpha-2 entries from Ubuntu iso-codes with English region names sorted by name. Preserve OT as the application's legacy Other option. Keep the [API catalog](../../server/src/Divine.Core/Auth/Countries.cs), [local rules](../../client/Divine%20Eclipse/Assets/Resources/Journey/Rules.json) and [English labels](../../client/Divine%20Eclipse/Assets/Resources/Journey/English.txt) in sync. The API validates the same codes on profile changes.

The San Francisco host offers simulated play and Phantom on Solana Devnet with the MagicBlock ledger. Keep the signing worker private. Never start a second sender with the same signers. Public clients use HTTPS and WSS through the player gateway.

## Consequences

A mixed-mode group must choose one queue together. Funded bot availability depends on test balances. Verify [configuration](https://64.23.177.184/config) and [countries](https://64.23.177.184/countries) after deploy. Existing receipt evidence describes previous sessions. A new server login does not prove a new payout.

The showcase hides download controls and denies direct and cross-site MP4 requests. Browser request headers can be imitated. Public playback cannot prevent recording.

## Source section

[Profile flow](../17-client-states-and-screens.md) and [Devnet wallet flow](../17-wallet-and-solana-sdk.md).
