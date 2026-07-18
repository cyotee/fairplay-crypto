# PRD — FairPlay Crypto (Multi-Engine)

| Field | Value |
|-------|--------|
| **Product** | FairPlay Crypto |
| **Repo** | [cyotee/fairplay-crypto](https://github.com/cyotee/fairplay-crypto) |
| **Status** | Planning (no implementation until PRD + implementation plan are accepted) |
| **Primary commercial channel** | Unity Asset Store (first) |
| **Reference crypto** | TypeScript `@manamesh/boardgameio-crypto` in [manamesh-games](https://github.com/cyotee/manamesh-games) |
| **Last updated** | 2026-07-18 |

---

## 1. Problem

Competitive multiplayer card and board games need **provably fair** dealing and reveal when peers do not trust a central dealer or each other. Browser/ManaMesh already has a TypeScript stack for this (`boardgameio-crypto`: mental poker / SRA, keychain admission, Merkle, threshold primitives, etc.).

Native and multi-engine studios (especially **Unity**) cannot consume that package cleanly. They need the same *ideas* and, where possible, the same *wire semantics*, packaged for their runtimes—without dragging in boardgame.io or a browser-only stack.

---

## 2. Product vision

Ship **engine-agnostic fair-play cryptography** as two first-class cores:

1. **C# core** — best path for Unity Marketplace and C#-first Godot/Redot users  
2. **Rust core** — best path for native plugins, GDExtension/GDScript, CLI/audit tools, optional WASM, stronger “single audited binary” narrative  

Both cores implement the **same protocol math and encodings**, validated by **shared golden vectors** (exported from / kept in lockstep with the TypeScript reference). Engine samples and multiplayer glue are **adapters**, not part of the pure crypto cores.

**Product framing (marketplace):**  
“Fair multiplayer card games without a trusted dealer” — mental poker / cooperative decrypt toolkit — **not** “boardgame.io for Unity.”

---

## 3. Goals

### 3.1 Product goals

- Enable multi-party **commutative encryption (SRA)** decks: key exchange → layered encrypt → shuffle → deal → cooperative peel/reveal  
- Enforce **public-key keychain admission** (curve checks, uniqueness, no shared seat keys under strict policy)  
- Keep **private keys off the wire and out of shared game state** (API and samples must make the correct path the default)  
- Provide **Merkle commitments** and related integrity helpers for hidden placement / board-style games  
- Offer a clear path to **threshold / HE-style** primitives (Feldman DKG, EC ElGamal-style ops, DLEQ, Shamir) as later modules  
- Support **Unity first**, then Godot, then Redot, without rewriting crypto per engine  
- Serve **two user cohorts** with dual projects rather than forcing one language on everyone  

### 3.2 Engineering goals

- **Pure crypto cores**: no UnityEngine, no Godot API, no boardgame.io types inside core libraries  
- **Behavioral parity** with the TypeScript reference for in-scope modules (via vectors + documented algorithms)  
- **Interoperability**: optional cross-runtime play/verify (e.g. browser table ↔ Unity client) when encodings match  
- Document security limits honestly (e.g. shuffle helpers vs full ZK shuffle proofs)  

### 3.3 Business goals

- Sellable **Unity Asset Store** package (docs + sample scene + clear license)  
- Secondary distribution for Godot/Redot (asset library / GitHub releases / paid support as decided later)  
- Do not block open collaboration on specs and vectors  

---

## 4. Non-goals (v1 and explicit exclusions)

| Non-goal | Rationale |
|----------|-----------|
| Replace `@manamesh/boardgameio-crypto` for web/boardgame.io | TS remains the browser/ManaMesh reference |
| Port boardgame.io `CryptoPlugin` 1:1 | Engine multiplayer stacks differ; ship pure crypto + integration guides |
| Full snarkjs / Circom parity in v1 | ZK is a separate product phase; JS-centric today |
| Real-money gambling features | Legal/product risk; fair-play skill games only in messaging |
| Hand-rolled secp256k1 curve arithmetic | Depend on maintained libs (NBitcoin.Secp256k1, libsecp256k1, `k256`, etc.) |
| Single shared runtime for all engines on day one | Dual cores by design; vectors unify behavior |
| Claiming full ZK shuffle / production Paillier from demo-sized code | Do not overclaim vs current TS reference maturity |

---

## 5. Users and use cases

### 5.1 Primary personas

| Persona | Needs | Preferred core |
|---------|--------|----------------|
| **Unity multiplayer studio** | Asset Store package, C# API, Mirror/Netcode/Fish-Net samples | C# |
| **Godot C# studio** | Same managed API as Unity where possible | C# |
| **Godot GDScript / no-C#** | GDExtension or plugin without Mono requirement | Rust |
| **Security-conscious / auditor** | One native lib, CLI verify, clear threat model | Rust |
| **ManaMesh / hybrid table** | Wire-compatible with TS crypto | Either (vectors) |
| **Tooling author** | Offline verify peels, commitments, deck integrity | Rust (CLI) or C# |

### 5.2 Core use cases

1. **Mental poker deal** — N players add encryption layers; deck shuffled under ciphertext; hands dealt still multi-layer; cooperative reveal peels layers  
2. **Keychain seat admission** — publish compressed public keys only; reject invalid curve points, duplicates, replace-under-strict-policy  
3. **Client-side encrypt binding** — local private key must match published public key before building ciphertexts  
4. **Merkle commit / open** — bind hidden board or loadout; open with proofs  
5. **Escrow / threshold (later)** — Shamir split of material; DKG / aggregate decrypt patterns for advanced demos  
6. **Cross-runtime verify (stretch)** — Unity produces peel share; TS host verifies structure and completes reveal  

---

## 6. Relationship to `boardgameio-crypto`

| Concern | Decision |
|---------|----------|
| Role of TS package | **Behavioral reference** and production web implementation |
| This repo | **Multi-engine product** (C# + Rust dual projects) |
| Monorepo link | This repo is a **submodule** of `manamesh-games` so agents/devs can open TS reference and engine work side by side |
| Naming | Product name **FairPlay Crypto**; avoid “boardgameio” in marketplace title |
| Plugin layer | TS `CryptoPlugin` stays boardgame.io-specific; engines get **guides + samples**, not a fake plugin clone |
| Drift control | Shared **golden vectors** + algorithm notes; CI on both cores against the same vectors |

Reference modules to port by priority (from TS package map):

| Priority | Module area | Notes |
|----------|-------------|--------|
| P0 | Mental poker SRA, types (`EncryptedCard`, layers), deck helpers | Marketplace MVP |
| P0 | Keychain + policies | Safety critical |
| P0 | secp256k1 validation / identity helpers | Shared foundation |
| P1 | Commitments + shuffle integrity helpers | Document non-ZK limits |
| P1 | Merkle, SHA-256, stable canonical encoding | Placement / integrity |
| P2 | Shamir SSS | Escrow patterns |
| P2 | ECDSA, EC ElGamal exp, Feldman DKG, DLEQ | Threshold suite |
| P3 | Paillier | Only if upgraded beyond demo sizing, or labeled demo |
| Later | ZK range proofs | Separate initiative |

---

## 7. Dual-project architecture (decision)

### 7.1 Decision summary

We adopt a **hybrid as dual projects**, not a single language with afterthought bindings:

```
                    ┌──────────────────────────────┐
                    │  Spec + golden vectors       │
                    │  (shared contract)           │
                    └──────────────┬───────────────┘
               ┌───────────────────┼───────────────────┐
               ▼                   ▼                   ▼
        ┌─────────────┐     ┌─────────────┐     ┌─────────────┐
        │ C# core     │     │ Rust core   │     │ TS reference│
        │ (product A) │     │ (product B) │     │ (ManaMesh)  │
        └──────┬──────┘     └──────┬──────┘     └─────────────┘
               │                   │
    Unity / Godot C# / Redot    GDExtension / native
    Asset Store packaging       plugin / CLI / WASM
```

### 7.2 Why dual (pros we accept)

| Benefit | Detail |
|---------|--------|
| Serve both cohorts | Managed C# users and native/GDScript/security users |
| Marketplace speed | C# path can ship Unity pure managed package without native plugin matrix |
| Long-term core | Rust path supports one audited binary, GDExtension, CLI, optional WASM |
| Risk isolation | A packaging failure on Asset Store does not block Rust releases (and vice versa) |
| Honest packaging | Each core uses idiomatic distribution for its ecosystem |

### 7.3 Costs we accept

| Cost | Mitigation |
|------|------------|
| Two implementations to maintain | Golden vectors as single source of behavioral truth; shared algorithm doc |
| Temporary feature lag between cores | PRD phases: C# leads marketplace MVP; Rust tracks P0 then catches up |
| No shared source with TS | Vectors + optional cross-language tests; not a goal to auto-transpile |
| More repo structure / CI | Clear layout: `spec/`, `csharp/`, `rust/`, `vectors/`, `docs/` (exact tree in implementation plan) |

### 7.4 Language tradeoffs (recorded)

#### C# core

**Pros:** Unity-native; faster Asset Store MVP; shared assembly for Unity + Godot C# + Redot C#; simpler buyer DX; avoid day-one native plugin matrix.  
**Cons:** Weaker single-binary multi-language story; secret hygiene needs discipline (GC, prefer bytes over long-lived secret strings); GDScript users need another path; dual maintenance vs TS.

#### Rust core

**Pros:** Strong multi-runtime story; security narrative; GDExtension without C#; CLI/audit tools; performance; natural home for heavier/ZK work later.  
**Cons:** Unity native plugin friction (per-platform binaries, IL2CPP, WebGL pain); slower MVP; FFI surface; higher CI/support cost.

#### Hybrid dual-project (chosen)

**Pros:** Best of both user bases; commercial and “serious native” tracks; vectors keep interoperability.  
**Cons:** Explicit dual maintenance; need strict process so cores do not diverge silently.

### 7.5 Rules that apply to both cores

1. **Never** put private keys in shared multiplayer state or RPC/move payloads — ciphertexts / peels / commitments only  
2. **Never** depend on engine types inside `core`  
3. **Never** invent secp256k1 — use maintained libraries  
4. **Always** admit public keys through keychain-equivalent policy APIs  
5. **Always** bind local encrypt key to published public key on the client before submitting layers  
6. **Always** document what is integrity vs zero-knowledge  
7. Prefer **byte-oriented secrets** in public APIs; hex only at serialization boundaries  

---

## 8. Engine strategy

| Priority | Engine | v1 approach | Notes |
|----------|--------|-------------|--------|
| 1 | **Unity** | C# core + sample scene(s) + multiplayer-agnostic docs | Asset Store primary; optional later native plugin wrapping Rust |
| 2 | **Godot 4** | C# package reusing C# core; Rust GDExtension for GDScript path | Two Godot offerings over time is OK |
| 3 | **Redot** | Same artifacts as Godot family with compatibility matrix | Not a third crypto port |

**Multiplayer frameworks:** document patterns for popular stacks (e.g. Mirror, Netcode for GameObjects, Fish-Net, Godot MultiplayerAPI). Cores remain transport-agnostic.

---

## 9. Scope phases

Phases are product milestones, not a commitment to calendar dates until the implementation plan assigns them.

### Phase 0 — Spec & vectors (blocking)

- Algorithm and encoding notes for P0 modules (SRA, keychain, card point mapping, hex/point formats)  
- Export **golden vectors** from TS reference (or dual-authored with TS parity tests)  
- Public API sketch for C# and Rust (names may differ; semantics must match)  
- Threat model + security disclaimer draft (for store listing)  

### Phase 1 — C# core MVP + Unity package

- SRA encrypt/decrypt/layers/deck helpers  
- Keychain policies (strict mental-poker default)  
- secp256k1 validation helpers  
- Unit tests vs golden vectors  
- Unity sample: multi-seat key exchange → encrypt layers → cooperative reveal (can be local/simulated network first)  
- Documentation for “prepare locally, send ciphertexts only”  

### Phase 2 — C# P1 modules + Godot C#

- Commitments / shuffle integrity helpers (honest labeling)  
- Merkle + hashing + canonical encoding  
- Godot 4 C# sample reusing core assembly  
- Redot smoke packaging  

### Phase 3 — Rust core P0/P1 parity

- Same P0 (and then P1) modules in Rust  
- CLI: verify vector file / peel structure  
- GDExtension prototype for GDScript  
- Optional: Unity native plugin wrapping Rust (only if demand)  

### Phase 4 — Advanced modules

- Shamir, threshold suite (DKG, ElGamal-style, DLEQ, ECDSA as applicable)  
- Paillier only with explicit security level decision  
- Cross-runtime interoperability demo (TS ↔ C# or TS ↔ Rust)  

### Phase 5 — ZK / research track (optional product line)

- Range proofs / shuffle ZK as separate packaging and claims  
- Likely Rust-first native/WASM; not required for mental-poker MVP  

---

## 10. Success metrics

| Metric | Target (planning-level) |
|--------|-------------------------|
| Vector parity | 100% of P0 vectors pass on C# and Rust when each core claims P0 complete |
| Unity MVP | Installable package + sample completes encrypted deal/reveal without private keys in network mock |
| Safety defaults | Public APIs do not require callers to pass long-term private keys into “shared state” helpers |
| Docs honesty | Store/README do not claim ZK or production HE beyond implemented guarantees |
| Dual-core lag | After Phase 3, P0 feature lag between C# and Rust is zero for released tags |

---

## 11. Risks and mitigations

| Risk | Impact | Mitigation |
|------|--------|------------|
| Core divergence | Fairness bugs, broken interop | Golden vectors in CI; release only when vectors green |
| Overclaimed crypto | Reputation / legal | Explicit security section; no ZK claims without proofs |
| Asset Store friction | Delayed revenue | Pure C# v1; native plugins optional later |
| Dual maintenance burnout | Stalled Rust or C# | Phase Rust after C# MVP; shared spec reduces re-design |
| Secret leakage in samples | User copy-paste vulns | Sample review checklist; API names that push prepare-local pattern |
| hash-to-curve / card map mismatch | Cross-engine desync | Vectors for every card ID → point mapping rule |
| Demo Paillier shipped as secure | User harm | Exclude or hard-label demo; upgrade or omit |

---

## 12. Licensing & distribution (direction, not final)

To be finalized in the implementation plan / legal pass:

- **Spec + vectors:** prefer open (e.g. MIT/Apache) so both cores and TS stay aligned  
- **C# Unity package:** commercial Asset Store listing and/or dual license  
- **Rust crate:** open or dual; CLI free; paid support optional  
- Align with existing MIT on `boardgameio-crypto` where code is ported with attribution  

No secrets, private keys, or proprietary third-party card IP in this repo.

---

## 13. Repository layout (planned)

Exact tree may be refined in the implementation plan; intended shape:

```
fairplay-crypto/
├── PRD.md                 # this document
├── README.md
├── docs/                  # threat model, algorithms, engine guides
├── spec/                  # normative encoding + protocol notes
├── vectors/               # golden test vectors (shared)
├── csharp/                # C# solution / core + tests
├── rust/                  # Rust workspace / core + tests
├── samples/
│   ├── unity/             # Unity sample project or package samples
│   ├── godot/             # Godot C# / GDExtension samples
│   └── redot/             # packaging notes or sample
└── tools/                 # vector export/import, CI helpers
```

---

## 14. Dependencies on the monorepo

When this repo is a submodule of `manamesh-games` (e.g. `packages/fairplay-crypto`):

| Path | Use |
|------|-----|
| `packages/boardgameio-crypto` | TS reference implementation and tests |
| `.grok/skills/boardgameio-crypto` | Agent rules for mental poker / keychain (web stack) |
| Game packages (poker, timestreams, …) | Real-world protocol usage patterns |

Submodule consumers should still treat **this repo’s `spec/` + `vectors/`** as the multi-engine contract once they exist; until then, TS tests are the de facto oracle.

---

## 15. Open questions (resolve in implementation plan)

1. Final product / package names on Asset Store and NuGet/crates.io  
2. Exact secp256k1 dependencies per language  
3. Whether card-point derivation is hash-to-curve or fixed lookup tables per game deck  
4. Minimum Unity / Godot / .NET versions  
5. License text for dual commercial + open tracks  
6. Whether Rust Unity plugin is ever in-scope or GDExtension-only for native  
7. Process for proposing vector changes (TS-first vs dual PR)  
8. Support policy for WebGL / consoles  

---

## 16. Acceptance criteria for leaving “planning only”

Implementation may begin when:

- [ ] This PRD is accepted (or revised with explicit deltas)  
- [ ] An **implementation plan** exists covering Phase 0–1 tasks, repo bootstrap, CI, and first Unity sample scope  
- [ ] P0 module list and non-goals are unchanged or explicitly re-scoped in that plan  
- [ ] Ownership of golden-vector export from TS is assigned  

---

## 17. Document history

| Date | Change |
|------|--------|
| 2026-07-18 | Initial PRD: dual C#/Rust projects, Unity→Godot→Redot, reference to boardgameio-crypto, hybrid architecture decisions |
