# FairPlay Crypto

Multi-engine **fair-play cryptography** for multiplayer card and board games: mental poker (SRA), public-key keychain admission, Merkle commitments, threshold helpers, and related primitives.

This repository hosts **dual core projects** (C# and Rust) so game studios can pick the runtime that fits their engine and threat model. Wire formats and golden test vectors keep both cores interoperable with each other and with the TypeScript reference implementation.

## Status

**Planning.** Implementation starts after the PRD and implementation plan are agreed.

See **[PRD.md](./PRD.md)** for product goals, dual-core decisions, engine targets, and phased scope.

## Reference implementation

The browser / boardgame.io-oriented TypeScript package lives in the ManaMesh monorepo:

- Package: `@manamesh/boardgameio-crypto` / `@cyotee/boardgameio-crypto`
- Monorepo path (when checked out as a submodule consumer): `packages/boardgameio-crypto`
- Upstream monorepo: [manamesh-games](https://github.com/cyotee/manamesh-games)

That package is the **behavioral reference** (algorithms, policies, encodings). This repo does **not** replace it for the web/boardgame.io stack; it extends the same design to Unity, Godot, Redot, and native toolchains.

## Dual cores (planned)

| Core | Primary users | Packaging |
|------|---------------|-----------|
| **C#** | Unity Asset Store, Godot C#, Redot C# | Managed library, pure C# preferred for v1 |
| **Rust** | GDExtension, CLI/auditors, native plugins, optional WASM | Native library + thin engine bindings |

Correctness contract: **algorithm spec + shared golden vectors**, not “one language only.”

## Engines (priority order)

1. **Unity** — commercial channel (Asset Store)
2. **Godot 4** — C# package; GDExtension via Rust core
3. **Redot** — treat as Godot-family packaging, not a third rewrite

## License

TBD in PRD / implementation plan (likely dual track: open core + commercial engine packages). Placeholder: see repository settings after first release decision.
