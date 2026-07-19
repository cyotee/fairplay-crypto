# ManaMesh Fairplay Crypto

Multi-engine **fair-play cryptography** under the **ManaMesh** brand: mental poker (SRA), public-key keychain admission, Merkle commitments, shuffle integrity proofs, Shamir, threshold helpers, Paillier, and cut-and-choose ZK shuffle.

## Status

**Milestone A + B modules implemented** in this repo (open core + Unity package layout + tests + publish-readiness docs).

| Doc | Purpose |
|-----|---------|
| **[PRD.md](./PRD.md)** | Product requirements |
| **[IMPLEMENTATION_PLAN.md](./IMPLEMENTATION_PLAN.md)** | Phases and exit checklists |

**Positioning:** multiplayer/P2P cryptography for securing secrets and verifying fairness — **not** a gambling or cryptocurrency product.

## Quick start (open core)

```bash
cd csharp
dotnet test
```

Package: **`ManaMesh.Crypto`** (`netstandard2.1`, MIT)  
Dependency: **NBitcoin.Secp256k1** (managed).

## Product shape

| Piece | Role |
|-------|------|
| **`ManaMesh.Crypto`** | Open-source, engine-agnostic C# core |
| **ManaMesh Fairplay** (`com.manamesh.fairplay`) | Commercial Unity package (`unity/ManaMesh.Fairplay/`) |
| **Rust core** | Deferred (`rust/README.md`) |

## Netcode

**Bring your own.** DTOs + `IFairplayMessageSink` / `IFairplayMessageSource` + `MultiSeatSimulator`. No Mirror/NGO/Fish-Net dependency.

## Modules

| Area | Namespace |
|------|-----------|
| SRA mental poker | `ManaMesh.Crypto.MentalPoker` |
| Keychain | `ManaMesh.Crypto.Keychain.KeyRegistry` |
| Commit–reveal shuffle | `ManaMesh.Crypto.Shuffle` |
| Merkle | `ManaMesh.Crypto.Merkle` |
| Transport | `ManaMesh.Crypto.Transport` |
| Shamir / Threshold / Paillier / ZK | `Shamir`, `Threshold`, `Paillier`, `Zk` |

## Samples

Under `unity/ManaMesh.Fairplay/Samples~` and exercised by `SampleScenariosTests` via the simulator.

## License

MIT — see [LICENSE](./LICENSE) and [THIRD_PARTY_NOTICES.md](./THIRD_PARTY_NOTICES.md).
