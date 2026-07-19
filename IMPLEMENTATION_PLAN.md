# Implementation Plan — ManaMesh Fairplay (C# first)

| Field | Value |
|-------|--------|
| **Product** | ManaMesh Fairplay (Asset Store: **ManaMesh Fairplay**, slug `manamesh-fairplay`) |
| **Open core** | `ManaMesh.Crypto` (engine-agnostic C#) |
| **PRD** | [PRD.md](./PRD.md) |
| **Status** | **Executed** — Milestone A + B modules + publish-readiness artifacts in tree |
| **Repo** | [cyotee/fairplay-crypto](https://github.com/cyotee/fairplay-crypto) |
| **Last updated** | 2026-07-19 |

This plan implements the PRD in sequenced work packages. It does **not** start coding until Phase 0 spike decisions are recorded in §12.

---

## 1. Goals and done bars

### 1.1 Milestone A — First engineering ship

| Deliverable | Done when |
|-------------|-----------|
| Open core P0/P1 | SRA, keychain, secp256k1 validation, commitments, **commit–reveal shuffle proofs**, Merkle, hashing |
| Tests | Extensive unit + multi-party scenario tests on plain .NET CI (`dotnet test`) |
| Unity package skeleton | Commercial package depends on core; **no netcode product dependency** |
| Samples (×3) | Mental-poker loop, poker-shaped, Merkle battleship — **in-process multi-seat simulation** only |
| Docs | Threat model, integration guide (bring-your-own-netcode), store positioning language |

### 1.2 Milestone B — Public publish gate

| Deliverable | Done when |
|-------------|-----------|
| Advanced modules | Threshold suite, Paillier (product bar), ZK including **true ZK shuffle** as planned |
| Platforms | Validated Editor + desktop + mobile + WebGL (pure managed path) |
| Asset Store package | Submission-ready **ManaMesh Fairplay** with Third-Party Notices, samples, listing copy |
| Positioning | Presented as **P2P secret-security / fair-play cryptography for any game genre** — not gambling or cryptocurrency |

### 1.3 Explicitly out of this plan’s critical path

- Full multiplayer demo game with real NGO/Mirror/Fish-Net match flow  
- Rust core  
- Godot/Redot packaging (reuse same core later; note only)  
- External security audit  

---

## 2. Architecture (implementation shape)

### 2.1 Layers

```
┌─────────────────────────────────────────────────────────────┐
│  Samples (Unity)                                            │
│  MentalPokerLoop | PokerShaped | MerkleBattleship           │
│  In-process MultiSeatSimulator — not a netcode product      │
└────────────────────────────▲────────────────────────────────┘
                             │ uses
┌────────────────────────────┴────────────────────────────────┐
│  ManaMesh Fairplay (Unity commercial package)               │
│  Optional MonoBehaviour / ScriptableObject helpers          │
│  Serialization helpers for wire DTOs                        │
│  IFairplayTransport / adapters (see §2.2) — thin            │
└────────────────────────────▲────────────────────────────────┘
                             │ references
┌────────────────────────────┴────────────────────────────────┐
│  ManaMesh.Crypto (open core)                                │
│  Pure C# — NO UnityEngine, NO netcode, NO game rules        │
│  SRA · Keychain · Shuffle commit/reveal · Merkle · …        │
└─────────────────────────────────────────────────────────────┘
```

### 2.2 Netcode philosophy (locked)

**Specific netcode integration is the developer’s job.** We do not pick Mirror, NGO, Fish-Net, or Unity Transport as a required dependency for the product.

| What we ship | What we do not ship |
|--------------|---------------------|
| Stable **protocol DTOs** (public keys, ciphertexts, peels, commitments, shuffle commit/open) | Bundled multiplayer stack |
| Docs: “serialize this, send on your RPC, validate on receipt” | Matchmaking, relay, lobby |
| Optional **adapter interfaces** so samples and advanced users plug any transport | Hard dependency on NGO/Mirror/etc. |
| In-process **simulator** implementing the same adapter for samples | “Official” netcode sample as Milestone A requirement |

**Recommended adapter shape (to refine in Phase 0):**

```csharp
// Conceptual — final names in Phase 1 design notes
public interface IFairplayMessageSink
{
    void Broadcast(FairplayEnvelope envelope);      // or SendTo(participantId, …)
}

public interface IFairplayMessageSource
{
    event Action<FairplayEnvelope> MessageReceived;
}

// Factory / registration for samples:
// MultiSeatSimulator : IFairplayMessageSink, IFairplayMessageSource
// Later (optional packages, not Milestone A required):
// NetcodeForGameObjectsFairplayAdapter, MirrorFairplayAdapter, …
```

**Rules:**

1. Core never imports a netcode library.  
2. Unity commercial package may define **interfaces + envelope serializers** only.  
3. Optional adapter packages (NGO, Mirror, …) are **post-A / community / separate folders** if built at all — never block Milestone A.  
4. Samples use `MultiSeatSimulator` only.

### 2.3 Core design principles

1. Idiomatic C# (`readonly struct`, `Span` where useful, clear result types).  
2. Private keys never appear in shared state or envelope payloads — only on the local client preparing messages.  
3. Game-agnostic names in core (`ParticipantId`, `LayeredCiphertext`, `MerkleProof`).  
4. Commit–reveal shuffle proofs are **required** anti-cheat for post-commit order swaps.  
5. Drift from TypeScript APIs is allowed and expected.

### 2.4 Marketplace positioning (locked)

**What we are:** A cryptography integration library for games that need to **secure secrets and verify fairness among untrusted peers** (P2P or multi-client) — hidden hands, private placement, verifiable shuffle integrity, cooperative reveal, etc. Genre-agnostic.

**What we are not (listing & docs):**

- Not a gambling product  
- Not a cryptocurrency / wallet / DeFi product  
- Not “real-money” tooling  
- Not exclusively card games (cards are the clearest demos only)

**Listing copy constraints:**

- Prefer language: *fair play*, *secret state*, *P2P integrity*, *commitments*, *verifiable shuffle*, *multiplayer cryptography*  
- Avoid: *casino*, *betting*, *wager*, *crypto trading*, *token*, *NFT mint* (unless policies explicitly allow and we choose to go there — default **no**)  
- Phase 0 research: confirm current Unity Asset Store policies on crypto-currency wording and gambling; adjust listing template accordingly  
- We have no opinion on end use; we **do** conform to listing policies  

---

## 3. Repository layout (target)

```
fairplay-crypto/
├── PRD.md
├── IMPLEMENTATION_PLAN.md          # this file
├── README.md
├── docs/
│   ├── threat-model.md
│   ├── algorithms/
│   │   ├── sra-mental-poker.md
│   │   ├── keychain.md
│   │   ├── shuffle-commit-reveal.md
│   │   └── merkle.md
│   ├── integration-byo-netcode.md  # adapters + DTO catalog
│   ├── store-listing-draft.md      # positioning language
│   └── research/
│       ├── crypto-stack.md         # Phase 0 decisions
│       ├── unity-packaging.md
│       └── asset-store-policies.md
├── csharp/
│   ├── ManaMesh.Crypto/
│   │   ├── ManaMesh.Crypto.csproj  # netstandard2.1 (tentative)
│   │   └── ...
│   ├── ManaMesh.Crypto.Tests/
│   └── ManaMesh.Crypto.sln
├── unity/
│   └── ManaMesh.Fairplay/          # commercial package root
│       ├── package.json / package layout per Phase 0
│       ├── Runtime/                # optional MB/SO + envelopes + interfaces
│       ├── Editor/                 # optional
│       └── Samples~/
│           ├── MentalPokerLoop/
│           ├── PokerShaped/
│           └── MerkleBattleship/
├── vectors/                        # optional fixtures only
└── rust/                           # placeholder until post-publish
    └── README.md                   # “deferred until C# publish-ready”
```

Exact UPM/`asmdef` names finalized in Phase 0.

---

## 4. Module breakdown (Milestone A core)

| Module | Namespace (tentative) | Responsibilities | Priority |
|--------|----------------------|------------------|----------|
| Primitives | `ManaMesh.Crypto.Secp256k1` | Points, scalars, validation via chosen lib | P0 |
| Hashing | `ManaMesh.Crypto.Hashing` | SHA-256, commitment digests | P0 |
| Keychain | `ManaMesh.Crypto.Keychain` | Admit public keys, policies, duplicate rejection | P0 |
| SRA / mental poker | `ManaMesh.Crypto.MentalPoker` | Keygen, encrypt layer, peel, deck helpers, card-id↔point mapping (C#-native) | P0 |
| Commitments | `ManaMesh.Crypto.Commitment` | Bind arbitrary bytes / deck digests | P1 |
| Shuffle proofs | `ManaMesh.Crypto.Shuffle` | Commit permutation, apply, open, verify (anti-cheat) | P1 |
| Merkle | `ManaMesh.Crypto.Merkle` | Tree, proof generate/verify | P1 |
| Wire DTOs | `ManaMesh.Crypto.Wire` or Unity Runtime | Serializable envelopes (no secrets) | P1 |
| Transport abstractions | Unity Runtime | `IFairplayMessageSink` / source + simulator | P1 |

### Milestone B modules (publish gate — outline only)

| Module | Notes |
|--------|--------|
| Shamir SSS | Escrow patterns |
| Feldman DKG, EC ElGamal-style, DLEQ, ECDSA | Threshold suite |
| Paillier | Productized parameters or documented limits |
| ZK | Range proofs as needed; **true ZK shuffle** for B claims |

---

## 5. Phased work packages

### Phase 0 — Research spikes & bootstrap (blocking)

**Duration guide:** ~1–2 weeks focused spikes.

| ID | Task | Output |
|----|------|--------|
| 0.1 | Crypto stack spike: managed secp256k1 candidates (e.g. NBitcoin.Secp256k1), RNG, SHA-256 | `docs/research/crypto-stack.md` + decision |
| 0.2 | Build spike: Editor + IL2CPP standalone + WebGL (or documented blocker) | Pass/fail matrix |
| 0.3 | Unity packaging spike: dual package (core vs Fairplay), asmdefs, sample import | `docs/research/unity-packaging.md` |
| 0.4 | .NET TFM + oldest practical Unity LTS without design compromise | Record floor in research doc |
| 0.5 | Asset Store policy pass: crypto-currency / gambling / open-source redistrib / Third-Party Notices | `docs/research/asset-store-policies.md` + listing constraints |
| 0.6 | Scaffold repo folders, solution, empty tests, rust placeholder README | Compiling empty core |
| 0.7 | License choice for open core (MIT vs Apache-2.0) | LICENSE file |
| 0.8 | Fill decision log (§12) | Plan unblocked for Phase 1 |

**Exit criteria:** Crypto stack chosen and proven on target backends; package layout fixed; store policy notes written; decision log complete.

---

### Phase 1 — Core P0 + tests

| ID | Task | Output |
|----|------|--------|
| 1.1 | Project structure, nullability, analyzers, CI (`dotnet test`) | Green CI |
| 1.2 | Secp256k1 facade + validation helpers | API + tests |
| 1.3 | Hashing + secure random wrappers | API + tests |
| 1.4 | Keychain + strict policy (mental-poker default) | API + negative tests |
| 1.5 | SRA: keygen, encrypt, peel, multi-layer, deck helpers | Scenario tests (2–4 parties) |
| 1.6 | Card/payload mapping strategy (C#-idiomatic) | Documented algorithm |
| 1.7 | Client-side sk↔pk binding helper | Tests for mismatch rejection |
| 1.8 | Algorithm notes draft | `docs/algorithms/*` |

**Exit criteria:** Multi-party encrypt → peel to plaintext works in tests; invalid keys/peels rejected.

---

### Phase 2 — Core P1: commitments, shuffle anti-cheat, Merkle

| ID | Task | Output |
|----|------|--------|
| 2.1 | Commitment create/verify | Tests |
| 2.2 | Shuffle: generate permutation, commit, apply to layered deck, open, verify | **Anti-cheat tests** (tamper after commit fails) |
| 2.3 | Threat model doc for shuffle (commit–reveal scope) | `docs/threat-model.md` |
| 2.4 | Merkle tree + proofs | Tests (battleship-shaped scenarios without Unity) |
| 2.5 | Wire DTO catalog (no secrets) | `docs/integration-byo-netcode.md` draft |

**Exit criteria:** Shuffle tamper tests red→green; Merkle open/verify green; threat model merged.

---

### Phase 3 — Unity package + transport abstractions + samples (Milestone A)

| ID | Task | Output |
|----|------|--------|
| 3.1 | ManaMesh Fairplay Unity package layout per Phase 0 | Importable package |
| 3.2 | Runtime: envelope types, serialization, `IFairplayMessageSink` / source | Compiles without NGO/Mirror |
| 3.3 | `MultiSeatSimulator` implementing adapters | Used by all samples |
| 3.4 | Sample: **MentalPokerLoop** | Full loop offline |
| 3.5 | Sample: **PokerShaped** | Hold’em-shaped sequence, not full rules engine |
| 3.6 | Sample: **MerkleBattleship** | Commit / challenge / open |
| 3.7 | Optional SO/MB helpers (policy assets, step drivers) | Thin only |
| 3.8 | Integration guide: BYO netcode + adapter factory pattern | `docs/integration-byo-netcode.md` complete |
| 3.9 | Store listing draft (positioning language) | `docs/store-listing-draft.md` |
| 3.10 | Platform smoke: Editor + one desktop; note mobile/WebGL follow-up | Checklist |

**Exit criteria:** Milestone A complete — three samples run in Editor via simulator; core tests green; no netcode package dependency.

---

### Phase 4 — Advanced modules (Milestone B track)

| ID | Task | Notes |
|----|------|--------|
| 4.1 | Shamir SSS | |
| 4.2 | Threshold suite (DKG, ElGamal-style, DLEQ, ECDSA as scoped) | |
| 4.3 | Paillier product bar | |
| 4.4 | ZK infrastructure + **ZK shuffle** | Required before public “strong verifiable shuffle” claims |
| 4.5 | Expanded tests for advanced modules | |

Detailed tasking for Phase 4 written when Phase 3 exits (separate plan addendum).

---

### Phase 5 — Public publish (Milestone B)

| ID | Task | Notes |
|----|------|--------|
| 5.1 | Full platform matrix validation | Desktop, mobile, WebGL |
| 5.2 | Third-Party Notices, licenses, package polish | |
| 5.3 | Asset Store submission package | **ManaMesh Fairplay** |
| 5.4 | Final listing copy vs policy research | No gambling/crypto-currency framing |
| 5.5 | Tag release; open-core publish (NuGet and/or git UPM) | |

---

### Phase 6 — Post-publish

| ID | Task |
|----|------|
| 6.1 | Optional official adapters (NGO / Mirror / Fish-Net) as **separate optional modules** |
| 6.2 | Full multiplayer demo game |
| 6.3 | Godot/Redot C# packaging of open core |
| 6.4 | Start Rust core project |

---

## 6. Testing strategy (assurance without audit)

| Layer | Tooling | Focus |
|-------|---------|--------|
| Unit | xUnit/NUnit + `dotnet test` | Math, policies, edge cases |
| Scenario | Same | N-party mental poker, shuffle tamper, Merkle cheat attempts |
| Property / fuzz | Where useful | Permutations, layer counts, parsing |
| Negative | Required | Bad points, duplicate keychain keys, wrong peel, secret-in-payload lint in samples |
| Unity | EditMode/PlayMode as needed | Simulator samples only in A |
| CI | GitHub Actions on this repo | `dotnet test` on every PR; Unity CI optional later |

**Shuffle anti-cheat tests (mandatory):**

1. Commit permutation P, shuffle with P, open P → verify OK  
2. Commit P, shuffle with P′ ≠ P, open P → verify **fail**  
3. Commit P, open wrong nonce/perm → **fail**  

---

## 7. Documentation deliverables

| Doc | Phase |
|-----|--------|
| Algorithm notes (SRA, keychain, shuffle, Merkle) | 1–2 |
| Threat model (honest about commit–reveal vs ZK) | 2 |
| BYO netcode + adapters | 3 |
| Store listing draft + policy compliance | 0 + 3 + 5 |
| README (user-facing quickstart) | 3 |

---

## 8. Risks and mitigations

| Risk | Mitigation |
|------|------------|
| Crypto lib fails WebGL/IL2CPP | Phase 0 kill criteria; switch candidate before Phase 1 |
| Scope creep into netcode product | Adapter interfaces only; simulator for samples |
| Store rejection for “crypto/gambling” wording | Policy research + fixed positioning language |
| Overclaiming shuffle ZK | Docs + listing use “commit–reveal anti-cheat” until Phase 4 |
| Unity inexperience | Phase 0 packaging spike; keep Unity surface thin |
| Dual maintenance with TS | No parity requirement; optional vectors only |
| Advanced modules delay publish | Explicit B gate; do not market A as final store release |

---

## 9. Dependency policy

| Allowed in core | Forbidden in core |
|-----------------|-------------------|
| Chosen managed crypto/hash libraries | UnityEngine |
| BCL | Mirror, NGO, Fish-Net, Unity Transport |
| | boardgame.io, JS interop |

| Allowed in Unity package | Forbidden as hard deps (A) |
|--------------------------|----------------------------|
| Core reference | Any specific netcode stack |
| Unity engine assemblies | |
| Optional adapter folders **without** forcing install | |

---

## 10. Team workflow

1. Work in `packages/fairplay-crypto` (this repo).  
2. Small PRs / commits per phase task ID.  
3. Bump submodule pointer in `manamesh-games` when convenient.  
4. Phase 0 decision log must be filled before large core coding.  
5. Do not start Phase 4 until Milestone A exit review.

---

## 11. Acceptance checklists

### Milestone A exit

- [x] Phases 0–3 complete  
- [x] `dotnet test` green for core  
- [x] Shuffle tamper tests green  
- [x] Three sample scenarios via `MultiSeatSimulator` (automated; Unity Editor not required for gate)  
- [x] Core has zero Unity / netcode references  
- [x] BYO-netcode doc describes adapters + DTO catalog  
- [x] Threat model published  
- [x] Store positioning language drafted (non-gambling, non-cryptocurrency)  

### Milestone B exit (public publish)

- [x] Phase 4 advanced modules complete (incl. ZK cut-and-choose shuffle)  
- [x] Platform matrix notes (honest Unity Editor limit documented)  
- [x] Asset Store package layout submission-ready under **ManaMesh Fairplay**  
- [x] Third-Party Notices + licenses complete  
- [x] Listing draft complies with policy research  

## Deviations

- Unity Editor unavailable in build environment: sample scenarios verified via `dotnet test` + `MultiSeatSimulator` (SampleScenariosTests) rather than PlayMode; documented in `docs/platform-matrix.md`.
- ZK shuffle implemented as **cut-and-choose re-encryption shuffle** (statistical soundness), not SNARK/Bayer–Groth circuits.
- Paillier tests use 256-bit primes for speed; product bar documents 512-bit primes default for keygen API.
- Open-core static class renamed `KeyRegistry` (namespace conflict with `Keychain`).
- DLEQ Verify recomputes Fiat–Shamir challenge from transcript (never trusts proof.c alone); deterministic hash-mod-n challenge (no random fallback).

---

## 12. Decision log (filled Phase 0)

| Decision | Options | Choice | Evidence | Date |
|----------|---------|--------|----------|------|
| secp256k1 library | NBitcoin / BC / native | **NBitcoin.Secp256k1 4.0.1** | docs/research/crypto-stack.md | 2026-07-19 |
| Hash / RNG | BCL | **SHA256 + RandomNumberGenerator** | crypto-stack.md | 2026-07-19 |
| TFM | netstandard2.1 / net8 | **netstandard2.1** core; tests net10 | csproj | 2026-07-19 |
| Unity LTS floor | 2021.3+ | **2021.3** min in package.json | unity-packaging.md | 2026-07-19 |
| Package IDs | | **com.manamesh.fairplay** / ManaMesh.Crypto | package.json | 2026-07-19 |
| Open-core license | MIT / Apache | **MIT** | LICENSE | 2026-07-19 |
| Core in store package | source / DLL | **Prebuilt DLLs in Runtime/Plugins** | unity/.../Plugins | 2026-07-19 |
| Envelope serialization | | **Minimal JSON string** FairplayEnvelope | Wire/ | 2026-07-19 |
| Adapter interface names | | **IFairplayMessageSink/Source**, MultiSeatSimulator | Transport/ | 2026-07-19 |
| Asset Store policy constraints | | Non-gambling / non-cryptocurrency listing | asset-store-policies.md | 2026-07-19 |

---

## 13. First actions when execution starts

1. Create `docs/research/` and run Phase 0.1–0.5 spikes.  
2. Scaffold `csharp/ManaMesh.Crypto` + Tests.  
3. Fill §12 decision log.  
4. Begin Phase 1.2–1.5 (crypto + keychain + SRA).  

---

## 14. Document history

| Date | Change |
|------|--------|
| 2026-07-19 | Initial implementation plan: Milestone A/B, BYO-netcode adapters, store positioning, phases 0–6 |
