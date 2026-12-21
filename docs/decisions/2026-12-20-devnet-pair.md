# Two-player Devnet test

Two developers need a four-seat room without changing general queue timing. The optional DevnetPair settings require a wallet, next room ID and Unix expiry. Only a Solana queue with that wallet and exactly two humans qualifies. The first player must have waited at least two seconds. Standard bot funding and human payment gates apply. A different room consuming the ID or reaching expiry disables the exception. The second human is the next eligible player in the public queue.

## Recurring developer tests after m10

With DevnetPair__Repeat enabled and two distinct configured wallets, the normal Solana queue fills two bot seats whenever exactly those two players wait together. The oldest wait must reach two seconds. This setting survives service restarts and is independent of the next room ID. It does not isolate a private queue. Standard four-human matchmaking, simulated queues, funding checks and receipt requirements remain unchanged. Refill the test wallets when fewer than two have ticket funds.
