# Sample: Mental Poker Loop

Uses `MultiSeatSimulator` only (bring-your-own netcode in production).

Logic is implemented and tested in `ManaMesh.Crypto.Tests` / `csharp/samples/SampleRunner` so it runs without the Unity Editor:

1. Keychain admit for N seats  
2. Layered SRA encrypt of a small deck  
3. Commit–reveal shuffle  
4. Cooperative peel to recover multiset of payloads  

See `docs/integration-byo-netcode.md`.
