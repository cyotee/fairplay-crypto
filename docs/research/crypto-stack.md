# Phase 0 — Crypto stack decision

| Decision | Choice | Evidence |
|----------|--------|----------|
| secp256k1 | **NBitcoin.Secp256k1 4.0.1** (managed) | Pure managed; netstandard2.1; no P/Invoke (WebGL/mobile friendly) |
| Hash | **System.Security.Cryptography.SHA256** | BCL; available on Unity IL2CPP |
| RNG | **RandomNumberGenerator** | Cryptographic RNG for keys/nonces |
| TFM (open core) | **netstandard2.1** | Unity default API compatibility level; Godot C# compatible |
| Hand-rolled curve math | **No** | Use maintained library only |

## Spike notes

- `ECPubKey.TweakMul` used for SRA point×scalar layers.
- Modular inverse via `BigInteger` mod curve order for peel.
- Hash-to-curve: try-and-increment with `GE.TryCreateXOVariable`.

## Rejected for Milestone A

- Native libsecp256k1 P/Invoke (WebGL / Asset Store friction)
- BouncyCastle (heavier; not needed if NBitcoin.Secp256k1 works)
