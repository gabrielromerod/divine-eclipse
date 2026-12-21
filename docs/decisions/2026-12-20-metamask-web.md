# MetaMask on Solana Devnet

## Context

Players requested MetaMask on the hosted browser release. The existing server verifies a Solana challenge and a partially signed transaction. The [MetaMask browser extension supports Devnet](https://github.com/MetaMask/metamask-docs/blob/main/metamask-connect/troubleshooting/index.md). Its default Solana connection may select another network.

## Decision

Use a desktop browser picker for Phantom and MetaMask. Discover MetaMask through EIP-6963 and use the [MetaMask Multichain API client](https://www.npmjs.com/package/@metamask/multichain-api-client/v/0.12.0) to request only Solana Devnet, with signMessage and signTransaction. Require one authorized Solana account. Check it before and after each signature. Do not request Ethereum access, submit a transaction from the browser or fall back to another network or wallet. Closing the game wallet clears its local session without revoking other site permissions in the extension.

## Consequences

Both wallets use the same funded queue. Server custody, settlement, test USDC amounts and simulated play stay unchanged. The existing Unity bridge name remains for compatibility. Phone builds keep Phantom. A fixture test is not proof of an extension approval or payout.

## Source

Player request for hosted MetaMask support and [wallet flow](../17-wallet-and-solana-sdk.md#browser-connection).

## Build and verification

The WebGL postprocessor appends the [pinned client and ISC notice](../../client/Divine%20Eclipse/Assets/Editor/Journey/MetaMaskClient.txt) to the existing same-origin bridge. No CDN or gateway route is needed. To reproduce the bundled portion, install the exact package above and esbuild 0.25.12 in a disposable folder. Bundle this entry with esbuild --bundle --platform=browser --minify, retaining the ISC notice before the output.

```js
import {getMultichainClient,getDefaultTransport} from '@metamask/multichain-api-client';
window.createEclipseMetaMaskClient=()=>getMultichainClient({transport:getDefaultTransport({defaultTimeout:80000})});
```

Run `node --test client/Tools/web_wallet.test.mjs` with the existing locked web3.js dependencies. The tests use the expired two-party transaction fixture and no network access. For real acceptance, use the [isolated wallet checklist](../17-wallet-and-solana-sdk.md#browser-connection).
