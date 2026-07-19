# ManaMesh FairPlay Crypto

Multi-engine **fair-play cryptography** under the **ManaMesh** brand: mental poker (SRA), public-key keychain admission, Merkle commitments, shuffle integrity proofs, and (before public publish) threshold / HE / ZK modules.

## Status

**Planning complete — ready for Phase 0 spikes.** Implementation follows the plan after Phase 0 decisions are logged.

| Doc | Purpose |
|-----|---------|
| **[PRD.md](./PRD.md)** | Product requirements and locked decisions |
| **[IMPLEMENTATION_PLAN.md](./IMPLEMENTATION_PLAN.md)** | Phases, architecture, BYO-netcode, Milestone A/B |

**Positioning:** multiplayer/P2P cryptography for securing secrets and verifying fairness — **not** a gambling or cryptocurrency product.

## Product shape

| Piece | Role |
|-------|------|
| **`ManaMesh.Crypto`** | Open-source, engine-agnostic **C#** core (no Unity types) |
| **ManaMesh Fairplay** | **Commercial** Unity Asset Store package (slug `manamesh-fairplay`; integration + samples) |
| **Rust core** | **Later**, only after C# is ready to publish |
| **Godot / Redot C#** | Reuse the same open C# core (after Unity path) |

## Reference (TypeScript)

Browser / boardgame.io stack (separate product, inspiration only):

- Package: `@cyotee/boardgameio-crypto`
- Monorepo path: `packages/boardgameio-crypto` in [manamesh-games](https://github.com/cyotee/manamesh-games)

The C# work is a **reimplementation**. APIs may diverge; there is no shared runtime code with TypeScript.

## Netcode

**Bring your own.** The library does not require Mirror, Netcode for GameObjects, Fish-Net, or any other stack. We define message DTOs and optional transport **adapter interfaces**; samples use an in-process multi-seat simulator. Developers wire envelopes to their RPCs.

## Milestone bars

1. **Milestone A** — C# core + tests + Unity samples (in-process multi-seat simulation)  
2. **Milestone B (public publish)** — A + advanced modules (threshold, Paillier, ZK shuffle as required) + Asset Store readiness + platform validation 

## Platforms (Unity)

Goal: **Editor, desktop, mobile, WebGL** (and other Unity targets) via **pure managed C#** where possible.

## License

- Open core: open source (exact license TBD in plan)  
- Unity integration package: commercial Asset Store  

See PRD §12.
