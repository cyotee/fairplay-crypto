# Bring-your-own netcode

ManaMesh Fairplay does **not** depend on Mirror, Netcode for GameObjects, Fish-Net, or Unity Transport.

## Adapter surfaces

```csharp
// ManaMesh.Crypto.Transport
IFairplayMessageSink   // Broadcast / SendTo
IFairplayMessageSource // MessageReceived
IFairplayTransportFactory
MultiSeatSimulator     // in-process implementation for samples/tests
```

## Envelope rules

- Type: `public_key`, `layered_deck`, `peel_share`, `shuffle_commit`, `shuffle_open`, `merkle_root`, `merkle_open`, …
- Payload: public data only (hex ciphertexts, commitments, peels)
- **Never** put `privateKey` / `sk` in payload JSON

## Developer integration steps

1. Hold `CryptoKeyPair.PrivateKey` only in local player state (not networked).
2. Build messages with `FairplayEnvelope`.
3. `sink.Broadcast(envelope)` via your adapter that maps to RPCs/Commands.
4. On receive, parse payload and call core verify/peel APIs.

## Sample path

All three samples use `MultiSeatSimulator` only. Optional future adapters (NGO/Mirror) are separate modules and never required.
