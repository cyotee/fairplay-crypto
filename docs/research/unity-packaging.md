# Phase 0 — Unity packaging decision

| Decision | Choice |
|----------|--------|
| Display name | **ManaMesh Fairplay** |
| Slug | `manamesh-fairplay` |
| UPM package name | `com.manamesh.fairplay` |
| Open core | `ManaMesh.Crypto` (netstandard2.1 DLL or source under `Plugins/ManaMesh.Crypto`) |
| Layout | UPM package under `unity/ManaMesh.Fairplay/` |
| Samples | Embedded `Samples~` (MentalPokerLoop, PokerShaped, MerkleBattleship) |
| Netcode deps | **None** — BYO adapters |
| Unity LTS floor | **2021.3 LTS** minimum practical (netstandard2.1); develop against latest LTS; pure managed C# |
| asmdef | `ManaMesh.Fairplay.Runtime` references prebuilt/core source; no Mirror/NGO |

## Embedding open core

Milestone A ships open-core **source + built netstandard2.1 assembly** path:

1. Build `csharp/ManaMesh.Crypto` → copy DLL + NBitcoin.Secp256k1.dll into `Runtime/Plugins/` for store packaging, **or**
2. Git UPM consumers reference the C# project via local path during monorepo dev.

CI: `dotnet test` on open core is the source of truth for crypto correctness.
