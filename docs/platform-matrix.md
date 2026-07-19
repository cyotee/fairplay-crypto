# Platform matrix — ManaMesh Fairplay / ManaMesh.Crypto

| Target | Support intent | Notes |
|--------|----------------|-------|
| .NET `dotnet test` CI | **Supported** | Source of truth for crypto |
| Unity Editor | **Supported** | Pure managed C# |
| Desktop standalone (Win/macOS/Linux) | **Supported** | IL2CPP or Mono; managed deps only |
| iOS / Android | **Supported** (design) | No native crypto plugins in A/B core path |
| WebGL | **Supported** (design) | Managed NBitcoin.Secp256k1; no P/Invoke |
| Consoles | Best-effort | Same managed code; subject to platform cert |

## Environment limits (this implementation workspace)

Unity Editor was **not installed** in the build agent used for Milestone execution. Crypto correctness is validated via `dotnet test`. Unity package layout and samples are structural + drive core APIs through `MultiSeatSimulator` in automated tests and sample programs.

## IL2CPP / stripping

- Prefer explicit `link.xml` if stripping removes crypto types (document if observed).  
- Avoid reflection-only entry points for core APIs.
