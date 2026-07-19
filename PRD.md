# PRD — ManaMesh FairPlay Crypto (Multi-Engine)

| Field | Value |
|-------|--------|
| **Product line** | **ManaMesh** FairPlay Crypto |
| **Working package names** | Open core: `ManaMesh.Crypto` (C#); commercial Unity: **ManaMesh Fairplay** (slug `manamesh-fairplay` where required) |
| **Repo** | [cyotee/fairplay-crypto](https://github.com/cyotee/fairplay-crypto) |
| **Status** | Planning (no implementation until PRD + implementation plan are accepted) |
| **Primary commercial channel** | Unity Asset Store (first) |
| **Reference crypto** | TypeScript `@cyotee/boardgameio-crypto` in [manamesh-games](https://github.com/cyotee/manamesh-games) (`packages/boardgameio-crypto`) |
| **Last updated** | 2026-07-19 |

---

## 0. Requirements decisions (locked from clarification)

These supersede earlier defaults where they conflict.

| # | Topic | Decision |
|---|--------|----------|
| 1 | **First internal milestone** | C# **core** + **unit tests** + **Unity sample(s)** (local / offline / simulated multiplayer). Full multiplayer demo game is **later**. |
| 2 | **Rust** | **After** C# is complete and **ready to publish**. No parallel Rust track until then. |
| 3 | **API vs TS** | Consistency with boardgame.io-crypto is **nice-to-have**, not binding. **Drift freely** where C#/Unity idioms are clearer or safer. Different engine ⇒ different API surface is expected. |
| 4 | **Language-native design** | Prefer C# types and patterns (`Span`/`ReadOnlySpan`, `readonly struct`, `IReadOnlyList`, secure random, etc.) over porting TS shapes 1:1. Card→point mapping and encodings may **intentionally differ** from TS when that improves this product. |
| 5 | **Examples vs library design** | See §5.3. **Examples** cover full mental-poker loop, poker-shaped flow, and Merkle battleship. **Core library** stays game-agnostic (see layering). |
| 6 | **Distribution** | **Unity Asset Store first** for the commercial Unity integration package. Display name: **ManaMesh Fairplay**; slug `manamesh-fairplay` where required. |
| 7 | **Platforms** | **Editor, desktop, mobile, and WebGL** — aim for every platform Unity supports for a pure managed C# package. |
| 8 | **Unity version floor** | Support **latest** Unity; choose the **oldest LTS still practical** without compromising design quality (no hard floor fixed until spike). Prefer pure managed C# to maximize platform reach. |
| 9 | **Shuffle proofs** | **In scope and essential** — developers use them as integrity / anti-fraud signals. Must document real threat model (see §11). |
| 10 | **Security assurance** | **No external audit budget.** Rely on extensive tests, threat-model docs, and honest claims. |
| 11 | **Advanced modules vs publish** | Paillier, ZK, and threshold suite can land in **later implementation phases**, but they are **required before public publish** (Asset Store / commercial launch). |
| 12 | **Licensing** | **Open core** (C# crypto, engine-agnostic) + **commercial Unity package** that integrates it. Same open core is reusable for Godot/Redot and other C# engines. |
| 13 | **Branding** | **ManaMesh** brand for this line and future P2P/decentralized tech. Avoid “boardgame.io” in marketplace naming. |
| 14 | **Golden vectors** | Optional test artifacts for regression / learning from TS — **not shared runtime code**. See §6.1. |
| 15 | **Workflow** | Day-to-day work in this repo (`packages/fairplay-crypto` submodule); bump pointer in `manamesh-games`. |
| 16 | **Netcode** | **Bring-your-own-netcode.** Core and commercial package do not depend on Mirror/NGO/Fish-Net/etc. Ship protocol DTOs + optional **transport adapter interfaces**; samples use an in-process simulator. Optional official adapters are post-A and never required. |
| 17 | **Marketplace positioning** | **P2P / multiplayer cryptography for securing secrets and verifying fairness in any game genre.** Not a gambling product; not a cryptocurrency product. Listing copy must conform to Asset Store policies (researched in implementation Phase 0). |

### Two different “done” bars

| Bar | Meaning |
|-----|---------|
| **Milestone A — First shippable engineering bar** | C# core (P0/P1 fair-play modules) + tests + Unity samples (offline/simulated). Not necessarily public store listing. |
| **Milestone B — Public publish bar** | Milestone A **plus** advanced modules (Paillier as productized, ZK as in-scope for publish claims, threshold suite) **plus** commercial Unity packaging, docs, and platform validation (Editor/desktop/mobile/WebGL). |

Implementation plan must schedule work so B is not mistaken for A.

---

## 1. Problem

Competitive multiplayer card and board games need **provably fair** dealing and reveal when peers do not trust a central dealer or each other. Browser/ManaMesh already has a TypeScript stack for this (`boardgameio-crypto`: mental poker / SRA, keychain admission, Merkle, threshold primitives, etc.).

Native and multi-engine studios (especially **Unity**) cannot consume that package cleanly. They need the same *class of capabilities*, packaged for C# engines—without dragging in boardgame.io or a browser-only stack.

---

## 2. Product vision

Ship **engine-agnostic fair-play cryptography** under the **ManaMesh** brand:

1. **C# open core first** (`ManaMesh.Crypto`) — Unity Asset Store integration package depends on it; Godot/Redot C# reuse the same core later  
2. **Rust core later** — only after C# is publish-ready; native/GDExtension/CLI/WASM cohort  

**Product framing (marketplace):**  
**ManaMesh Fairplay** — cryptography for securing secrets and verifying integrity among untrusted peers in multiplayer/P2P games (any genre).  
**Not** “boardgame.io for Unity.” **Not** a gambling or cryptocurrency product (demos may use cards; positioning stays genre-agnostic).

---

## 3. Goals

### 3.1 Product goals

- Multi-party **commutative encryption (SRA)** decks: key exchange → layered encrypt → shuffle → deal → cooperative peel/reveal  
- **Public-key keychain admission** (curve checks, uniqueness policies)  
- **Private keys stay local** — APIs and samples make the safe path the default  
- **Merkle commitments** for hidden placement / board-style games  
- **Shuffle integrity proofs** available as a first-class library feature (with honest threat model)  
- **Threshold / HE / ZK modules** before **public** publish  
- **Unity Asset Store** commercial package first; open core reusable on other C# engines  
- **ManaMesh** brand continuity  

### 3.2 Engineering goals

- **Pure crypto core**: no `UnityEngine`, no Godot API, no boardgame.io types  
- **Idiomatic C#** over TS API cloning  
- **Extensive automated tests** as primary assurance (no paid audit)  
- Platform-friendly: pure managed code preferred so Editor / desktop / mobile / WebGL share one implementation  
- Commercial Unity layer is thin integration + samples + docs, not a second crypto implementation  

### 3.3 Business goals

- Open-source core to grow adoption and enable non-Unity C# engines  
- Paid / commercial **Unity integration package** on the Asset Store  
- Rust product line only after C# publish path is solid  

---

## 4. Non-goals

| Non-goal | Rationale |
|----------|-----------|
| Replace `@cyotee/boardgameio-crypto` for web/boardgame.io | TS remains the browser/ManaMesh web reference |
| Port boardgame.io `CryptoPlugin` 1:1 | Engine multiplayer stacks differ |
| Bit-identical wire format with TS | Drift allowed/desired; optional golden vectors only for regression learning |
| Full multiplayer demo game in Milestone A | Explicitly later |
| Required dependency on a specific netcode stack | BYO netcode + optional adapters only |
| Gambling / cryptocurrency product positioning | Fair-play & secret security for general games |
| Rust work before C# publish-ready | Sequencing decision |
| External security audit before launch | No budget; testing + docs instead |
| Real-money gambling features | Legal/product risk |
| Hand-rolled secp256k1 | Use maintained libraries |
| Putting poker/battleship domain types in the open core | Domain stays in samples (see §5.3) |

---

## 5. Users, use cases, and sample strategy

### 5.1 Personas

| Persona | Needs |
|---------|--------|
| Unity studio | Asset Store package, C# API, clear samples, multiplayer-agnostic docs |
| C# multi-engine studio | Open core without Unity coupling (Godot/Redot later) |
| Protocol-minded developer | Keychain, peels, shuffle integrity, Merkle — not a full game engine |
| ManaMesh web developer | Separate TS package; optional conceptual alignment only |

### 5.2 Core use cases (library)

1. Mental poker deal/reveal loop  
2. Keychain seat admission  
3. Client-side encrypt binding (sk matches published pk)  
4. Merkle commit/open  
5. Shuffle commit → reveal/verify integrity  
6. (Publish bar) threshold, Paillier, ZK helpers  

### 5.3 What “headline sample” means (clarification)

**Headline / example samples** = **usage demos** that teach the library: scenes or small projects that call the API end-to-end. They are **not** the core product API.

You asked for three examples:

| Example | What it demonstrates |
|---------|----------------------|
| **Full mental-poker loop** | Keychain admit → layered encrypt → shuffle + proof material → deal → cooperative peel/reveal |
| **Poker-shaped flow** | Same primitives in a Hold’em-*shaped* sequence (blinds/order optional; not a full rules engine) |
| **Merkle battleship** | Commit board/placement → challenge/open with Merkle proofs |

**Full multiplayer demo game** (real netcode, matchmaking, production UX) remains **out of Milestone A**.

### 5.4 Library layering: how much game-specific structure is allowed

| Layer | Package / area | Allowed domain terms | Forbidden |
|-------|----------------|----------------------|-----------|
| **L0 Open core** | `ManaMesh.Crypto` | Crypto/protocol nouns: key, keychain, encrypted card/blob, layer, peel, commitment, shuffle proof, Merkle tree/proof, policy | Poker hand ranks, community cards, battleship grids, boardgame.io phases, `INVALID_MOVE` |
| **L1 Optional recipes** | `ManaMesh.Crypto.Recipes` or `...MentalPoker` helpers | Generic multi-party deck flow helpers (seat id as string/int, ordered participants) | Hard-coded “Texas Hold’em” rules |
| **L2 Unity commercial** | Asset Store package | MonoBehaviours, ScriptableObjects, inspector UX, sample scenes | Reimplementing crypto math |
| **L3 Examples** | `samples/` | Poker-shaped UI labels, battleship board, didactic game terms | Leaking into L0 public API |

**Principle:** The open core must stay **game-agnostic** so Godot/Redot and non-card games can reuse it. Poker and battleship live in **examples** (and maybe thin recipe helpers), not in core type names.

If a helper is useful in many games (e.g. “N parties each add one encryption layer”), it belongs in L1 with neutral names (`ParticipantId`, `LayeredCiphertext`), not `HoleCard` / `ShipCell`.

---

## 6. Relationship to `boardgameio-crypto`

| Concern | Decision |
|---------|----------|
| Role of TS package | **Inspiration and behavioral reference** for algorithms and policies — not a binding API contract |
| This repo | **ManaMesh multi-engine product** (C# first, Rust later) |
| Monorepo link | Submodule of `manamesh-games` for side-by-side reference |
| Naming | **ManaMesh** brand; no “boardgame.io” in store title |
| API parity | **Not required** — idiomatic C# wins |
| Shared runtime code | **None** — full reimplementation |

### 6.1 What “vector ownership” means (clarification)

You are **not** sharing C# and TypeScript **runtime code**. Reimplementation is complete.

**Golden vectors** (if we use them) are only **test data files**, for example:

```json
{
  "name": "sra_double_encrypt_decrypt",
  "privateKeys": ["…"],
  "cardId": "AS",
  "ciphertextAfterTwoLayers": "…",
  "layers": 2
}
```

Purpose:

- Catch regressions inside the **C#** suite (“did this refactor break peel?”)  
- Optionally compare against TS while learning the algorithms during port  
- Later: optional cross-checks if you ever want browser↔engine interop  

They are **not**:

- A shared library  
- A requirement that C# encodings match TS forever  
- Something users ship in production games  

**Decision for this product:** vectors are **optional internal tooling**. Prefer extensive **property-based and scenario tests in C#**. Importing TS fixtures is allowed during early port for confidence, then C# owns its suite. No ongoing “vector ownership” process is required unless we later choose strict interop.

### 6.2 Module map (C# first)

| Phase | Module area | Notes |
|-------|-------------|--------|
| P0 | SRA mental poker, layered ciphertext types, deck helpers | Milestone A core |
| P0 | Keychain + policies | Safety critical |
| P0 | secp256k1 via maintained library + validation | Foundation |
| P1 | Commitments + **shuffle proofs** | Essential for A; honest threat model |
| P1 | Merkle, hashing, canonical encoding | Battleship-style examples |
| A extras | Unity samples (3 examples), commercial package skeleton | Milestone A |
| P2 | Shamir SSS | Before public publish |
| P2 | ECDSA, EC ElGamal-style, Feldman DKG, DLEQ | Threshold suite; before publish |
| P3 | Paillier | Productized or clearly scoped; before publish |
| P3 | ZK (range / stronger shuffle as designed) | Before publish claims that need it |
| Post-publish | Rust core | After C# publish-ready |

---

## 7. Dual-project architecture (sequenced)

```
Phase now → C# publish-ready
┌─────────────────────────────────────┐
│  ManaMesh.Crypto (open, C#)         │
│  + tests + algorithm docs           │
└─────────────────┬───────────────────┘
                  │
     ┌────────────┴────────────┐
     ▼                         ▼
 Unity commercial package    Future: Godot/Redot C#
 (Asset Store)               (same core)
     │
     ▼
 samples: mental poker / poker-shaped / merkle battleship
 (offline / simulated multiplayer first)

Later → after C# ready to publish
┌─────────────────────────────────────┐
│  ManaMesh.Crypto (Rust)             │
│  GDExtension / CLI / native         │
└─────────────────────────────────────┘
```

### 7.1 Language notes

**C# (active):** Unity + multi-engine managed path; pure managed for max platform coverage.  
**Rust (deferred):** Start only when C# is publish-ready.

### 7.2 Rules for the C# core

1. Never put private keys in shared multiplayer state or network payloads — ciphertexts / peels / commitments only  
2. No engine types in `ManaMesh.Crypto`  
3. No hand-rolled secp256k1  
4. Keychain-style admission for public keys  
5. Client-side bind: local sk matches published pk before encrypt  
6. Document integrity vs zero-knowledge honestly  
7. Prefer byte-oriented secrets; hex only at boundaries  

---

## 8. Engine and platform strategy

| Priority | Target | Approach |
|----------|--------|----------|
| 1 | **Unity** | Commercial Asset Store package + samples; pure C# core |
| 2 | **Godot 4 C# / Redot** | Same open core; separate packaging later |
| 3 | **Rust hosts** | After C# publish-ready |

**Unity platforms (goal):** Editor, standalone desktop, iOS, Android, WebGL (and other Unity targets where pure managed code runs).  
**Multiplayer:** Milestone A samples use **local/simulated** multi-party flows. Real netcode demos later. Docs stay transport-agnostic (Mirror / Netcode / custom).

**Unity version:** Target latest; pick oldest LTS that does not force design compromises (decided in implementation spike).

---

## 9. Scope phases (aligned to two done bars)

### Phase 0 — Spec & project bootstrap

- Repo layout: `csharp/`, `docs/`, `samples/`, optional `vectors/`  
- Algorithm notes for P0/P1 (can diverge from TS)  
- Package naming, solution structure, test project  
- Unity version / .NET target spike for mobile + WebGL  

### Phase 1 — C# core P0 + tests

- SRA, keychain, curve validation, deck/layer helpers  
- Extensive unit + scenario tests  

### Phase 2 — C# core P1 + shuffle proofs + Merkle

- Commitments, shuffle proof API, Merkle  
- Threat-model doc for shuffle (essential for anti-fraud messaging)  

### Phase 3 — Milestone A: Unity commercial package + samples

- Open core packaged for UPM/Asset Store consumption  
- Three samples: mental-poker loop, poker-shaped, Merkle battleship  
- Offline / simulated multi-party only  
- Platform smoke: Editor + at least one desktop; plan mobile/WebGL validation  

### Phase 4 — Advanced modules (required before public publish)

- Shamir, threshold suite, Paillier (product bar), ZK as required for publish claims  
- Expand tests accordingly  

### Phase 5 — Milestone B: Public publish

- Asset Store submission readiness  
- Docs, licensing, security/limitations section  
- Platform matrix validation (desktop, mobile, WebGL as supported)  

### Phase 6 — Post-publish

- Full multiplayer demo game (optional product)  
- Godot/Redot C# packaging  
- **Rust core** project start  

---

## 10. Success metrics

| Metric | Target |
|--------|--------|
| Milestone A | Core tests green; three samples runnable in Editor without private keys in “network” mock payloads |
| Shuffle proofs | API usable from samples; docs state what is / is not detected |
| Platform | Pure managed path; WebGL/mobile builds not blocked by native plugins |
| Milestone B | Advanced modules present; store package complete; no ZK/HE overclaims |
| Open core reuse | Zero `UnityEngine` references in `ManaMesh.Crypto` |

---

## 11. Security & shuffle-proof honesty

### 11.1 Testing as assurance

- Unit tests, multi-party scenario tests, negative tests (bad keys, bad peels, duplicate keychain entries)  
- Fuzz / property tests where useful (permutations, layer counts)  
- No external audit planned pre-launch  

### 11.2 Shuffle proofs (Milestone A) — anti-cheat we ship first

**Commit-and-reveal shuffle proofs are in scope and required.** They are the first anti-cheat layer for deck order:

- Shuffler **commits** to a permutation (hash commitment) before/at shuffle  
- Deck is shuffled under encryption  
- **Later** (typically end of hand/match, or when protocol requires), permutation is **revealed** and checked against the commitment  
- **Prevents:** another player changing deck order *after* they committed (bait-and-switch on the shuffle)  
- **Does not provide:** a zero-knowledge proof that the shuffle was correct *without* ever revealing the permutation, or full privacy of the permutation forever  

**Messaging:** “Shuffle integrity / anti-cheat (commit–reveal)” — accurate for A.  
**True ZK shuffle** is **not** required for Milestone A; it is a **Milestone B** enhancement (see §11.3).

### 11.3 True ZK shuffle (Milestone B) — what it is and why it helps

A **zero-knowledge shuffle proof** lets a player prove:

> “I applied a valid permutation to this list of ciphertexts (and optionally re-randomized them), and I know that permutation — but I will not reveal which permutation it was.”

Peers verify a **proof object**, not the secret order itself.

| | Commit–reveal (A) | ZK shuffle (B) |
|--|-------------------|----------------|
| What others learn about the order | Hidden until open; fully known after reveal | Never need to learn the permutation to accept the shuffle |
| When fraud is catchable | At reveal / open time | At shuffle time (invalid proof ⇒ reject immediately) |
| Typical use | Honest play + post-hoc integrity; simpler crypto | Stronger P2P / untrusted shufflers; mid-game assurance |
| Cost | Cheap (hash + later open) | Heavier (SNARK/IPA-style proofs; more engineering) |

**Benefits for ManaMesh Fairplay (why B cares):**

1. **Earlier cheat detection** — A bad shuffle is rejected when submitted, not only when someone opens a commitment later.  
2. **No forced end-of-game leak of the permutation** — useful if revealing the exact shuffle map has strategic or privacy cost.  
3. **Stronger trust story for untrusted P2P** — commit–reveal assumes eventually opening; ZK suits adversaries who might stall, disconnect, or never open cleanly.  
4. **Marketing / security claims** — store copy can honestly say “verifiable shuffle without revealing order” only after ZK ships; until then we claim commit–reveal anti-cheat only.  

**Not required to ship A samples or core integrity.** Plan ZK shuffle (or equivalent) under Milestone B advanced modules alongside other ZK work.

---

## 12. Licensing & distribution

| Artifact | Intent |
|----------|--------|
| `ManaMesh.Crypto` (C# open core) | Open source (MIT or Apache-2.0 — finalize in plan) |
| Spec / docs | Open |
| Unity commercial package | Commercial Asset Store (integrates open core) |
| Samples | Prefer open or “usable with package”; finalize with legal pass |
| Rust (later) | TBD; default open core parallel |

---

## 13. Repository layout (planned)

```
fairplay-crypto/                 # repo name may stay; product brand is ManaMesh
├── PRD.md
├── README.md
├── docs/
│   ├── threat-model.md
│   ├── algorithms/
│   └── unity-integration.md
├── csharp/
│   ├── ManaMesh.Crypto/           # open core
│   ├── ManaMesh.Crypto.Tests/
│   └── ManaMesh.Crypto.Recipes/   # optional neutral helpers
├── unity/
│   └── ManaMesh.FairPlay.Unity/   # commercial integration package
├── samples/
│   ├── MentalPokerLoop/
│   ├── PokerShaped/
│   └── MerkleBattleship/
├── vectors/                       # optional fixtures only
└── rust/                          # empty / placeholder until Phase 6
```

---

## 14. Open questions (remaining)

1. Open-core NuGet id confirmation (`ManaMesh.Crypto` vs alternate)  
2. Exact open-source license (MIT vs Apache-2.0)  
3. Unity LTS floor after platform spike  
4. Which ZK suite at Milestone B (ZK shuffle required; range proofs / other circuits as scoped in plan)  
5. Paillier: production parameter sizes vs “supported module with documented limits”  
6. Commercial package pricing / EULA (out of engineering plan)  

---

## 15. Acceptance criteria for leaving planning

Implementation may begin when:

- [x] Clarifying requirements captured in this PRD (§0)  
- [x] **Implementation plan** written ([IMPLEMENTATION_PLAN.md](./IMPLEMENTATION_PLAN.md)) for Phases 0–3 (Milestone A), with Phases 4–5 as publish gate  
- [x] Package naming: **ManaMesh Fairplay** / `manamesh-fairplay`; open core `ManaMesh.Crypto`  
- [x] Shuffle: commit–reveal required in A; true ZK shuffle in B  
- [ ] Phase 0 spikes complete (crypto stack, packaging, store policies) before large-scale coding  
- [ ] Implementation plan accepted by stakeholders

---

## 16. Document history

| Date | Change |
|------|--------|
| 2026-07-18 | Initial PRD: dual C#/Rust, Unity→Godot→Redot, hybrid architecture |
| 2026-07-18 | Requirements lock: ManaMesh brand, C# first, API drift OK, three samples, Asset Store first, platforms, publish gate includes advanced modules, open core + commercial Unity, vectors clarified as optional tests only |
