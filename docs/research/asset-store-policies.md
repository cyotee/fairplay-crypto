# Phase 0 — Asset Store policy constraints (positioning)

Research date: 2026-07-19

## Positioning (locked)

**ManaMesh Fairplay** is a **cryptography integration library** for multiplayer/P2P games that need to:

- Keep local secrets off the wire
- Bind public keys (keychain)
- Layer-encrypt shared state (mental poker SRA)
- Commit–reveal shuffle integrity (anti-cheat for post-commit order swaps)
- Merkle-commit private placement

It is **not** marketed as:

- A gambling / casino / real-money product
- A cryptocurrency wallet, token, NFT, or trading product
- Exclusive to card games (cards are demos only)

## Listing language rules

| Prefer | Avoid (default) |
|--------|-----------------|
| fair play, P2P integrity, secret state, commitments, verifiable shuffle, multiplayer cryptography | casino, betting, wager, real-money, crypto trading, token mint, NFT |

## Submission hygiene

- Include **Third-Party Notices** (NBitcoin.Secp256k1 MIT, etc.)
- Open-core MIT license compatible with redistributing managed deps
- Samples must not embed private keys in network envelopes
- Review current Unity Asset Store submission guidelines before each upload (policies change)

## Compliance note

We have no opinion on end-user application domains; packaging and listing must **conform to store policies**. When uncertain, use the prefer column only.
