# Threat model — ManaMesh Fairplay

## Commit–reveal shuffle (Milestone A, shipped)

**Goal:** Detect a shuffler who changes deck order **after** committing to a permutation.

| Property | Status |
|----------|--------|
| Hide faces under encryption | Yes (SRA layers) |
| Hide permutation until open | Yes (hash commitment) |
| Detect post-commit order swap | **Yes** — verification fails |
| Zero-knowledge of permutation forever | **No** — open reveals π |
| Instant reject of all malicious shuffle strategies mid-hand | **No** |

**Messaging:** “Shuffle integrity / anti-cheat (commit–reveal)”. Do **not** call this ZK anti-cheat.

## ZK cut-and-choose shuffle (Milestone B, shipped)

**Goal:** Publish a re-encrypted shuffled deck without revealing the official permutation; open k−1 candidates via Fiat–Shamir.

| Property | Status |
|----------|--------|
| Official π not revealed | Yes (unopened candidate) |
| Soundness | Statistical (~1/k cheater success if one valid among k) |
| Re-encryption | Yes (scalar re-randomization per card) |

Upgrade path: larger k, multi-round, or circuit-based SNARK shuffles later.

## Private keys

- Never in shared state or `FairplayEnvelope` payloads
- `MultiSeatSimulator` refuses payloads that look like private keys
- Client binds sk to published pk before encrypt (`KeyRegistry.RequirePrivateKeyMatchesPublished`)

## Keychain

- Strict policy: valid finite secp256k1 points, unique seats, unique public keys, no replace

## Assurance

No external audit budget. Reliance on extensive automated tests (`dotnet test`) and honest docs.
