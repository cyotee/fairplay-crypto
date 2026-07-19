# ManaMesh FairPlay Crypto

Multi-engine **fair-play cryptography** under the **ManaMesh** brand: mental poker (SRA), public-key keychain admission, Merkle commitments, shuffle integrity proofs, and (before public publish) threshold / HE / ZK modules.

## Status

**Planning.** Implementation starts after the PRD and implementation plan are agreed.

See **[PRD.md](./PRD.md)** for product goals, locked requirements, layering, and phased scope.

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

## Milestone bars

1. **Milestone A** — C# core + tests + Unity samples (offline / simulated multiplayer)  
2. **Milestone B (public publish)** — A + advanced modules (threshold, Paillier, ZK as required) + Asset Store readiness + platform validation  

## Platforms (Unity)

Goal: **Editor, desktop, mobile, WebGL** (and other Unity targets) via **pure managed C#** where possible.

## License

- Open core: open source (exact license TBD in plan)  
- Unity integration package: commercial Asset Store  

See PRD §12.
