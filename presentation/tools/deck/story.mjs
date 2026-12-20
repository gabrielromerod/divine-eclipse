/** Spoken text and the evidence behind each beat. Each entry maps to one slide. */
export const trailer = '../site/media/the-pact.mp4';
export const repo = 'https://github.com/gabrielromerod/divine-eclipse';
export const program = 'https://explorer.solana.com/address/A3QVtTVCg1dSbuVbbWqeQu2prb7viU2XUoAQjLXV42v9?cluster=devnet';
export const install = 'https://explorer.solana.com/tx/fCLkk19wYC5ProY5Gbu4xJ2gsWiTMe1uR392xq18fzwGWXYxXBQRu7RoLMpvTJq9whTWxNZ8aeoRQbqctTJj4GK?cluster=devnet';
export const ticket = 'https://explorer.solana.com/tx/59nPFFkZUfyBktf5ejxbnj6ftJxeZHkKd5Ag3PiwXsPxymhiyNVDGbYoTLr7L6PakNYxFb9VPmT6VZZYHrnBbN4M?cluster=devnet';
export const rollup = 'https://explorer.solana.com/tx/32oUXfnMAQgN8rjyaJQo4uFgZ6znurGyq7HTn98HSmd1ZK39MHpJkZeKuGsGUyYBAV9yfryShkTCTmsdtCxryTud?cluster=custom&customUrl=https%3A%2F%2Fdevnet-us.magicblock.app';
export const base = 'https://explorer.solana.com/tx/3FF2Btv9tsCbTmAyxmGMU8gUYfXWuyV6tag6L5zZ3gKDB7ckn4r5rTkDHqoTQencrfpJXzURLX29yCfRdqRTNojg?cluster=devnet';
export const payout = 'https://explorer.solana.com/tx/5BWySNdJ6mTzzw2tg14N3pSiPgihtgDhLXzfTgxb5Kb1EV1xAdD6CghoNHpHC6p6q8qCzQeCcFEJXeYRug4CzFbZ?cluster=devnet';
export const secondTicket = 'https://explorer.solana.com/tx/44KXv9ffZU2TxRco7kd33Z18uj43xDY3zo6TWz1XwVCE2kUR2NZANECwzv2RyJC9jJXVQTUm5ByNWULBqg8dbpHT?cluster=devnet';
export const refund = 'https://explorer.solana.com/tx/3tezGcw5TczzxUpXd1oBhtcR88UxqLV4eVCohf11oaFk9WgLDKMCRDR5bDvByd3ab2gG964SQARyTK3M9LFtRABF?cluster=devnet';
export const evidence = '../site/evidence.html';

export const team = [
  'Renzo Josimar Felix Aponte',
  'Christian Maxim Ricardo Frisancho Mayorga',
  'Gabriel Eduardo Romero Diez',
  'Juan Aquino Espinoza',
];

export const story = [
  {
    cues: [
      '“Would you trust the god who has to kill you?”',
      'Athena asks Amaterasu. You play Amaterasu.',
    ],
    sources: [
      'The Pact, opening exchange. See presentation/video/script.md, lines 01 and 07.',
      'Divine Eclipse, Solana Blitz v11 event brief in docs/reference/blitz-v11-rules.md.',
    ],
  },
  {
    cues: [
      'If only the winner earned anything, sparing Athena could cost you everything. Then she offers a truce.',
    ],
    sources: [
      'Divine Eclipse, docs/06-match-flow.md, Combat and Result.',
      'The Pact, Athena’s offer in presentation/video/script.md, line 07.',
    ],
  },
  {
    cues: [
      'Athena is a bot in this simulation. She offers half the reward. Would you walk into striking distance?',
    ],
    sources: [
      'Divine Eclipse, docs/07-economy.md, Divine Contracts.',
      'WebGL room m3, art/evidence/online/trio/AllianceTerms-Web.jpg and Agreed-Web.jpg.',
    ],
  },
  {
    cues: [
      'You meet. Athena wins. You finish second and keep your share. We checked all 40 events in this simulation.',
    ],
    sources: [
      'WebGL room m3, art/evidence/online/trio/JoinedAltar-Web.jpg and Duel-Web.jpg.',
      'Simulated room m3, art/evidence/online/trio/audit.json. Event 35 credited 0.40 each. All 40 event digests matched and all 15 accounts closed at zero. No tokens moved.',
      'Divine Eclipse, docs/07-economy.md, Abandonment and redistribution.',
    ],
  },
  {
    cues: [
      'At five minutes the eclipse starts closing in. At twelve, the last relic draws survivors together.',
    ],
    sources: [
      'Divine Eclipse, docs/04-pantheons-and-champions.md, Full roster.',
      'Divine Eclipse, docs/09-mvp-scope.md, Planned scope, and docs/06-match-flow.md, Combat and The Final Eclipse.',
    ],
  },
  {
    cues: [
      'We tried the same truce on Devnet. Zeus paid through Phantom, split a reward with Ra and kept fighting without signing again.',
    ],
    sources: [
      'WebGL on macOS with Phantom, funded room W01 (m4). See presentation/site/evidence.html and docs/handoff-presentation.md at e9b781b4.',
      'The entry prompt and 0.40 provisional credit are original frames from art/evidence/online/blitz/browser/W01Entry4.jpg and W01Allies.jpg.',
      'Phantom could not preview the deposits. The tester checked both tickets independently. W01 finalized once despite a balance refresh warning. See docs/22-diagnosis.md, Blitz WebGL approvals.',
    ],
  },
  {
    cues: [
      'MagicBlock recorded 53 events. The server checked the returned ledger. One Solana transaction paid all four wallets.',
    ],
    sources: [
      'Divine Eclipse, docs/08-architecture.md, Multiplayer synchronization and Approved integration.',
      'Release e9b781b4, docs/devnet-evidence.md, Deployment and W01 winner payout. The program deployed at slot 535057940.',
      'The 14 checkpoints and the returned journal matched the replay. See art/evidence/online/blitz/W01-proof.json.',
    ],
  },
  {
    cues: [
      'Ra won. Zeus kept his share. In a second room, Amaterasu got her ticket back because combat never started. Quitting during play costs you your earnings.',
    ],
    sources: [
      'See the e9b781b4 release records in docs/devnet-evidence.md and art/evidence/online/blitz/funded-rooms.json. W01 paid 6.849996 test USDC and retained 1.150004 in the treasury. All 15 ledger balances closed at zero.',
      'The player paid 2.00 and received 1.394999, a net change of −0.605001. See art/evidence/online/blitz/W01-deltas.json and browser/W01ResultsFinal.jpg.',
      'In W02 (m6), an unpaid player left during funding. The payer recovered 2.00 test USDC. The 0.00001 test SOL fee remained separate. See W02-proof.json, W02-deltas.json and browser/W02Refund.jpg.',
    ],
  },
  {
    cues: [
      'Our proposal leaves ninety percent of each ticket for contracts, loot and prizes. The test tokens have no value.',
    ],
    sources: [
      'Divine Eclipse, docs/07-economy.md, Ticket and shared pot and Paid armor.',
      'The proposed reserve on four tickets is 0.80 test USDC. W01 retained 1.150004 in the treasury overall. The 10% proposal applies only to ticket sales.',
    ],
  },
  {
    cues: [
      'Now we want four people in the arena. How many agree to a split? How many actually show up at the altar?',
    ],
    sources: [
      'Proposed human playtest. In W01 one WebGL player faced three server bots. See docs/devnet-evidence.md, W01 winner payout.',
      'Divine Eclipse, docs/11-open-items.md, Server follow-up and Playtesting and release.',
    ],
  },
  {
    cues: [
      'The four of us built Divine Eclipse around one question. After that fight, would you trust Athena again?',
    ],
    sources: [
      'Divine Eclipse, project README at e9b781b4, Team.',
      repo,
    ],
  },
  {
    cues: [
      'Athena says, “You kept your word.” She did. But the truce lasts only until dawn.',
      'Pause, then give Amaterasu’s answer and invite the audience to watch The Pact.',
    ],
    sources: [
      'The Pact, closing exchange in presentation/video/script.md, lines 35 and 36.',
      'English captions in presentation/site/media/the-pact.vtt.',
    ],
  },
];
