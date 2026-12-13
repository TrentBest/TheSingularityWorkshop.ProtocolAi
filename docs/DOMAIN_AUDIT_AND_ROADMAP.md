<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# ProtocolAi Domain Audit and Roadmap

> **Current assessment (2026-12-13):** ProtocolAi implements two related contract surfaces: application-owned vocabulary identity and typed EventEnvelope v1 exchange. The portable fixture set is revision 1.3.0 with 12 scenarios, including valid gate-transition and downstream-notification handoffs. The public typed-payload codec enforces the same 196,608-character pre-parse bound as the envelope constructor. Culture-independent identity lookup is covered, and the .NET 10 playground's ASP.NET Core WebAssembly packages are updated to 10.0.16. The Identity and Event Observatory includes an optional six-station spatial Field Tour with keyboard navigation, inspection, and accessible direct-selection controls. The latest implementation/site source and Pages artifact validation passed; the browser remains a pedagogical fixture, while the local .NET playground is the executable sample. No live Pages deployment or NuGet publication is claimed.

## Latest verified implementation snapshot — 2026-12-13

- Latest verified implementation candidate: [a10600b82fd167c7bd56a89b4e5358456e519f5e](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/a10600b82fd167c7bd56a89b4e5358456e519f5e), `development`. Exact-head [build/test/package run #49142311787](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49142311787) passed restore, Release build, .NET 10 tests, coverage preparation/upload, NuGet pack, packaged documentation-path checks, source-level API guide checks, clean-consumer install/build, and artifact uploads. The `publish_nuget` job was skipped.
- Latest package artifact: `protocol-ai-nuget-package`, artifact ID `16688061952`, 2,510,646 bytes, ZIP SHA-256 `0e813b1bac36dea82afea94321a202b9897d371081d205a9f1392e281d091891`. Test/coverage artifact: `protocol-ai-test-results`, artifact ID `16687014744`, 73,305 bytes, ZIP SHA-256 `fe7c8d7d601a9369aa20ac4c2eaa2143bd26dbb2998f07659996b75a5c0365e5`. These are Actions artifacts, not published packages.
- Exact-head [Sith policy run #49142311807](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49142311807) passed; the live branch inventory remains exactly `development` and `master`.
- The latest Pages source remains [4bffb99bde33e297a1cbd37925f937971c39605f](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/4bffb99bde33e297a1cbd37925f937971c39605f), since the later changes are library/tests/docs rather than site changes. [Pages artifact validation #49081004770](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49081004770) passed static checks, inline JavaScript syntax validation, provenance stamping, and artifact upload. Artifact `github-pages` ID `16661369534`, SHA-256 `d8a00e6900fdfdb992d1314f830827ddddb335d55de7951dc8585d013d1199da`; deployment was skipped. This is artifact readiness, not a live deployment.
- The Field Tour now places six stations in a perspective-based CSS environment. Visitors navigate with WASD/arrows, adjust view with pointer movement, approach stations for proximity indication, and inspect through E or left-click. Direct accessible station buttons remain available; the stage receives keyboard focus on entry. This is not a WebGL/true 3D engine. The browser exhibit remains a pedagogical fixture and does not execute the .NET library, invoke a model, or grant host authority.
- The Pages workflow regression-checks the station markers, keyboard controls, pointer/click handlers, proximity calculation, focusable stage, reduced-motion support, and inline script syntax. A successful artifact build is not a deployment.
- Portable EventEnvelope v1 fixture set: revision **1.3.0**, **12 stable scenarios**. The valid handoff fixtures are `envelope.gate-transition.valid` and `envelope.downstream-notification.valid`. These prove ProtocolAi's local typed contract and fixture validation only; consumer-owned interoperability and host guarantees remain open.
- The public `ProtocolEventPayloadJson.Deserialize<T>` path rejects payload JSON above `ProtocolEventEnvelope.MaxPayloadCharacters` (196,608 UTF-16 characters) before parsing, matching the envelope constructor. `Typed_payload_reader_rejects_json_above_the_envelope_payload_limit_before_parsing` locks this direct-entry-point bound.
- Identity regression coverage includes culture-independent encoding and reference lookup under Turkish current culture, restoring the original culture after the test. The .NET 10 playground's ASP.NET Core WebAssembly and DevServer package references are 10.0.16.
- README and release-readiness documentation describe the spatial interaction, exact artifacts, and the distinction between artifact readiness and public deployment.
- NuGet publication remains disabled pending explicit authorization. No merge, release, branch deletion, or deployment was performed.

## Domain map

![Animated lifecycle showing the application-owned vocabulary, immutable ProtocolDefinition, known/literal/invalid outcomes, host policy, and a dashed future registration boundary.](images/protocol-ai-domain-lifecycle.svg)

The diagram separates implemented behavior from a future direction. The solid path is the current model: the domain owns meaning, ProtocolBuilder creates a definition, and the definition encodes/validates/resolves. The dashed path is a design question, not an existing API.

ProtocolAi now has **two implemented contract surfaces**, not one monolithic “AI protocol”:
1. **Vocabulary identity:** application-owned protocol/symbol IDs, immutable definitions, known references, explicit unknown literals, payload validation/resolution, deterministic description, and structural compatibility reporting.
2. **Typed event exchange:** EventEnvelope v1, closed event-kind/payload mappings, message/correlation/causation/idempotency fields, exact-candidate provenance claims, and typed validation of event-kind and causal metadata.

The event contracts are deliberately not a broker, CI evaluator, evidence verifier, durable replay engine, authorization layer, or universal application event bus. The [Event Envelope contract](EVENT_ENVELOPES.md) and [Cross-Repository Event Conformance plan](CROSS_REPOSITORY_EVENT_CONFORMANCE.md) own those details and identify which obligations must be proved by consuming hosts.

## What the current documentation already covers

- **First contact:** README explains the problem, WHAT / WHY / HOW, and links to the interactive local playground.
- **Learning paths:** non-technical, beginner, C# developer, general developer, AI exchange, examples, theory, reflection, consumption, and release-readiness guides.
- **Core semantics:** application-owned protocol IDs and symbol IDs; known values become qualified references; unknown values remain literals; undefined or wrong-protocol references are invalid.
- **Transport:** ProtocolPayloadJson documents the explicit reference-versus-literal wire representation.
- **Event exchange:** EventEnvelope v1 documents the closed typed event set, exact-candidate provenance, schema compatibility, causal metadata, and host-owned replay/delivery boundary; local typed round-trip and validation tests cover the library contract.
- **Public type documentation:** source-linked guides now cover the envelope/provenance, typed payload families, source/downstream payloads, typed factory/reader, and structural compatibility report; the event cluster has target-centered UML and use cases.
- **Theory:** mathematical foundations state narrow determinism and validation properties while explicitly not proving model correctness, authorization, or safe execution.
- **Visual learning:** the money shot, living flow, three-outcome comparison, and new lifecycle diagram explain different levels of the abstraction.
- **Executable learning:** the local Blazor WebAssembly playground calls the real C# library; candidate cloud responses are fixtures, not live LLM output. Its FSM_API-driven stage progression is a sample, not a hosted production service.
- **Ecosystem orientation:** [ECOSYSTEM_USAGE_MAP.md](ECOSYSTEM_USAGE_MAP.md) provides source navigation; [DOMAIN_INTEGRATION_DECISIONS.md](DOMAIN_INTEGRATION_DECISIONS.md) records evidence-backed adoption and non-adoption decisions.

## Findings: what is missing or needs a decision

### P0 — contract correctness and evidence

- [x] Run a clean .NET 10 restore, Release build, and full test suite on the implementation candidate; record exact results and commit. Candidate `0cea3c0abf4ca6ef23dde1d46740f94345cb6e59` passed build, tests with coverage, package creation, packaged API-guide assertions, and clean-consumer installation in [run #48471629861](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/48471629861), with Sith policy in [run #48471629836](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/48471629836). The subsequent documentation snapshot `d5d986f1d05b3502d5d309e2abde75c71427d549` also passed exact-head build/test/package/consumer validation in [run #47702008019](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/47702008019) and Sith policy in [run #47702008108](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/47702008108).
- [ ] Browser-test the playground's primary flow, invalid-reference path, reset/step behavior, and /hello route.
- [ ] Check every public API against its tests and XML documentation: null handling, empty inputs, exception types, duplicate names/IDs/values, ordinal matching, numeric overflow, and wrong-protocol references.
- [x] Review ProtocolPayloadJson for malformed shapes, missing fields, unknown fields, integer overflow, duplicate properties, size/count bounds, and round-trip compatibility; the named tests and [wire-contract guide](PROTOCOL_PAYLOAD_JSON.md) cover these cases.
- [x] Bound direct typed EventEnvelope payload deserialization to the same 196,608 UTF-16 character maximum enforced by the envelope constructor; the pre-parse regression test and `ProtocolEventPayloads.md` document this invariant.
- [x] Inspect generated NuGet package contents: README, MIT license, the `net10.0` target, API/theory Markdown guides, XML docs, and intentional docs/images were present; the package declared no runtime dependencies. The package was independently unpacked and hashed. The separate symbols/source-package policy (`.snupkg`) remains an explicit decision.
- [ ] Reconcile install instructions with the actually published NuGet version. The development project declares 0.1.0-alpha.3; this does not prove the same version is published.
- [x] Keep NuGet publication disabled until explicitly authorized; the workflow publish job is hard-disabled (`if: false`) and remains skipped in exact-head runs.

### P1 — consumer truth and navigation

- [ ] Keep the [ecosystem usage map](ECOSYSTEM_USAGE_MAP.md) aligned with active source branches, real API calls, and tests.
- [ ] AnyApp is the strongest confirmed host example: its vocabulary lives in WorkshopSemanticExchange.cs and its package reference lives in AnyApp.csproj. Link both directions.
- [ ] GrammarAi references qualified symbols through GrammarProtocolReference; document this as a lightweight identity seam, not a mandatory package dependency.
- [ ] FSM_UserIO carries SemanticIntent and optional ProtocolId. Explain why the primitive boundary is useful and why FSM_UserIO should not depend upward on ProtocolAi.
- [ ] FSM_COS is an indirect carrier through FSM_UserIO, not a reason for a direct ProtocolAi dependency.
- [x] Verified WebPage's composition-level example in [WorkshopCompositionTests.cs](https://github.com/TrentBest/WebPage/blob/master/SingularityHub.Tests/WorkshopCompositionTests.cs): it composes ProtocolAi and GrammarAi through FSM_COS and tests the resulting exchange/dependency closure. This is composition-level use, not proof that the WebPage application project directly references the ProtocolAi package.
- [x] Identified the parallel in-repository implementation in The/Architect/Workshop/Ai/ProtocolAi.cs. It is used by the Architect terminal and is not the ProtocolAi NuGet API; a deliberate migration/interop decision remains open.
- [ ] For each consumer promoted to confirmed usage, add a source path, small code excerpt, explanatory image only where useful, and a test link when a test exists.

### P2 — API design questions before 1.0

- [x] **Identity compatibility:** documented the durable-address policy: protocol/symbol IDs remain stable, published symbol IDs are never recycled, existing name/value meanings are preserved, and semantic changes require an explicit migration or new identity/version strategy. See [Identity Lifecycle](IDENTITY_LIFECYCLE.md).
- [x] **Definition versioning:** no intrinsic revision is embedded in ProtocolDefinition or ProtocolPayload. Hosts select and retain the trusted immutable definition and store its revision/fingerprint in their own persistence/exchange metadata when historical interpretation is required. EventEnvelope schemaVersion versions the envelope shape, not a vocabulary definition. See [Identity Lifecycle](IDENTITY_LIFECYCLE.md) and [Payload JSON compatibility](PROTOCOL_PAYLOAD_JSON.md).
- [x] **Unknown-value lifecycle:** Encode preserves unknown non-empty values as literals; ProtocolAi does not dynamically allocate or register IDs. Registry/allocator and publication authority remain host-owned; built definitions remain immutable. See [Identity Lifecycle](IDENTITY_LIFECYCLE.md) and [Domain Audit](DOMAIN_AUDIT_AND_ROADMAP.md).
- [x] **Cross-version compatibility:** documented additive compatibility, rejection of unknown IDs by older definitions, incompatible removal/redefinition, and host-owned historical-definition retention or domain-aware migration. See [Identity Lifecycle](IDENTITY_LIFECYCLE.md) and [Payload JSON compatibility](PROTOCOL_PAYLOAD_JSON.md).
- [x] **Canonicalization:** lookups are exact ordinal and case-sensitive; Unicode is not normalized; empty/whitespace literals are rejected. Any aliasing or normalization must be an explicit host/domain policy before Encode. See [Identity Lifecycle](IDENTITY_LIFECYCLE.md) and `ProtocolDefinition.Encode` tests.
- [x] **Serialization contract:** ProtocolPayload JSON intentionally has no embedded definition revision; unknown non-duplicate fields are ignored, duplicate fields and malformed shapes are rejected, and semantic symbol validity is checked against the host-selected definition. EventEnvelope v1 rejects unknown schema IDs/versions and requires a new schema version for incompatible changes. See [Payload JSON](PROTOCOL_PAYLOAD_JSON.md) and [EventEnvelope v1](EVENT_ENVELOPES.md).
- [x] **Reference ergonomics:** `ProtocolReference` is the canonical qualified `(ProtocolId, SymbolId)` pair; payloads carry the protocol ID once and each reference's symbol ID. Hosts can render that pair in their own logs/diagnostics. Existing GrammarAi bridges retain the equivalent qualified identity seam; no duplicate reference type is needed.
- [ ] **Public API surface:** confirm which helpers are necessary for the core and which are sample conveniences. Do not add types solely because they appear in the roadmap.

### P3 — useful extensions only after evidence

- [ ] A small cross-version compatibility checker if multiple real consumers need it.
- [ ] A host-owned registry/allocator abstraction if dynamic registration is a real requirement across more than one consumer.
- [x] Portable EventEnvelope v1 JSON fixtures with a versioned manifest and stable scenario IDs for independent consumers. Revision `1.3.0` contains 12 scenarios, including valid gate-transition and downstream-notification handoffs plus the existing malformed-envelope and causal-metadata negatives. Vocabulary/payload golden fixtures remain a separate candidate only if a real second consumer needs them.
- [ ] A hosted executable browser playground so readers can try the .NET library without installing the SDK. The current GitHub Pages Observatory is a static, pedagogical fixture; it is not the executable playground, and no deployment is claimed.
- [ ] Data-driven visualization where a sample state/payload feeds the UI directly, reducing duplicated hard-coded behavior between SVG and C#.
- [ ] Measured comparisons for payload size or token usage only if a concrete application and repeatable baseline exist. Integer identities alone do not guarantee fewer tokens or better model behavior.

## Things ProtocolAi should not absorb

- LLM clients, API keys, provider-specific request/response formats, prompt orchestration, or tokenizers.
- Grammar production rules or general program interpretation.
- Authorization, capability grants, user identity, or command execution.
- An implicit global registry that lets a model mint permanent symbols.
- Mutable definitions whose meaning can silently change after consumers have cached references.
- GUI or Renderer dependencies in the core package.

## Recommended order of work

1. Finish the cross-repository source audit and correct any stale claims/links.
2. Verify the current build, tests, playground, API contracts, and package contents.
3. Decide identity/version compatibility and unknown-value lifecycle before stabilizing the public API.
4. Add shared fixtures or a compatibility test only where two real consumers need them.
5. Consider hosting the playground after the static deployment is actually configured and validated.
6. Make a release decision from evidence; do not treat documentation completeness as proof of API stability.

## Historical verified baseline — 2026-12-06 (superseded 2026-12-10)

The previous baseline was `0cea3c0abf4ca6ef23dde1d46740f94345cb6e59`, with build/package run #48471629861, Sith run #48471629836, and a validated Pages artifact whose deployment was skipped. A later docs snapshot `d5d986f1d05b3502d5d309e2abde75c71427d549` also passed build/package run #47702008019 and Sith run #47702008108. These remain historical evidence and are superseded for implementation verification by the 2026-12-10 snapshot above.

The current Pages source was separately validated by the prior exact-head Pages artifact workflow; the browser Observatory is still a pedagogical fixture, not live .NET execution. The current implementation checkpoint does not claim a fresh Pages deployment or host-side interoperability.

ProtocolAi's implemented domain remains the two-surface model above: vocabulary identity plus typed event exchange. The EventEnvelope contract is not a broker, CI evaluator, evidence verifier, durable replay engine, authorization layer, or universal application event bus. Real host-side delivery, replay, authorization, and evidence verification remain consumer-owned obligations.
## Status language

Use **implemented** only when active source and tests support the claim; **indirect boundary** when data is merely carried; **candidate** for a plausible use not present in current code; and **legacy review** for older implementations whose current status has not been established. This vocabulary prevents the roadmap from accidentally becoming an architecture claim.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>

<p align="center">
  <a href="https://github.com/TrentBest">GitHub</a> ·
  <a href="https://coderlegion.com/">Coder Legion</a> ·
  <a href="https://www.patreon.com/c/TheSingularityWorkshop">Patreon</a> ·
  <a href="https://www.paypal.com/donate/?hosted_button_id=3Z7263LCQMV9J">PayPal</a>
  <br>
  <a href="https://github.com/TrentBest/FSM_API">FSM_API</a> ·
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization">FSM_Serialization</a> ·
  <a href="https://github.com/TrentBest/WebPage">WebPage</a>
</p>

<p align="center"><em>The Singularity Workshop — Tools for the curious, the bold, and the systemically inclined.</em><br><strong>Because state shouldn't be a mess.</strong><br><em>And because static boundaries are invitations to cause trouble.</em></p>
