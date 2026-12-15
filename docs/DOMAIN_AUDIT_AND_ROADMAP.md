<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# ProtocolAi Domain Audit and Roadmap

> **Current audit override — 2026-12-15 UTC:** The latest exact-head verified development/documentation head is [`5013c5625f844b309a074520bd06983da573d2aa`](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/5013c5625f844b309a074520bd06983da573d2aa). Exact-head .NET 10 build/test/package [#805](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49468162149) and independent Sith Policy [#458](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49468162168) both passed on the exact current development head. Restore, Release build, solution tests with coverage, NuGet pack, packaged documentation/API-guide checks, and clean-consumer install/build succeeded; the publish_nuget job was skipped. The two follow-up commits only refreshed this audit and the implementation-roadmap evidence; no runtime or Pages files changed. This documentation-only update records a partial CiAi typed source-event producer exercise and its source-pin mismatch caveat; it changes no ProtocolAi runtime behavior and does not close host interoperability. The source fixture manifest remains revision 1.4.0 with 17 scenarios. The latest recorded Pages deployment remains source `e58550944230b6232d9ba511a8dbe7c72611c605`, Pages run [#49193625686](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49193625686); The Pages source and workflow have now been updated together: site candidate [`6848c9e12d20552ea8ba4eaedac4a68c0b7d2eee`](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/6848c9e12d20552ea8ba4eaedac4a68c0b7d2eee) exposes fixture revision 1.4.0 / 17 and the Handoff trust boundary; Pages run [#59](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49470464245) is pending exact-source validation/deployment. The currently deployed readout remains 1.3.0 / 12 until that run succeeds. No browser acceptance is claimed.
>
> The branch evidence ledger was refreshed in [`9e05382`](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/9e0538205af18e205bfdb267850d85c21a3bcb1c): live branches are exactly `development` and `master`, there are no open PRs, and the live compare is 726 ahead / 48 behind. The previous ledger refresh `4ecb1c8` passed exact-head build/test/package [#49226850326](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49226850326) and Sith [#49226850222](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49226850222), including documentation, API-guide, clean-consumer, and artifact steps; NuGet publication was skipped. The current ledger commit `9e05382` is a documentation-only refresh and its own exact-head checks are not yet complete.
>
> **Domain boundary:** ProtocolAi owns application-defined vocabulary identity and typed EventEnvelope v1 contracts. Grammar structure, command proposals, provider communication, CI verdicts, durable delivery/replay, producer trust, authorization, and execution remain with their respective owning repositories/hosts. The current NuGet Gallery listing remains `0.1.0-alpha.2` (published prerelease); the exact published package source SHA/artifact digest has not been recovered. The latest recorded Observatory deployment remains source `e58550944230b6232d9ba511a8dbe7c72611c605`, Pages run [#49193625686](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49193625686); no newer deployment or human visual acceptance is claimed.

> **Current assessment (2026-12-14):** ProtocolAi implements two bounded contract surfaces: application-owned vocabulary identity and typed EventEnvelope v1 exchange. The latest documentation-only candidate `cbf73cd3812711a8149481d25c73a7104aeb899f` (over implementation candidate `e58550944230b6232d9ba511a8dbe7c72611c605`) passed the .NET 10 build/test/package workflow [#49207786869](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49207786869) and Sith policy [#49207786799](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49207786799). Its Observatory input-performance change is deployed from site source `e58550944230b6232d9ba511a8dbe7c72611c605` by Pages run [#49193625686](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49193625686). NuGet publication remains owner-controlled and was skipped.

## Latest deployed Pages and experience snapshot — 2026-12-14

- **Deployed Pages source:** [`e58550944230b6232d9ba511a8dbe7c72611c605`](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/e58550944230b6232d9ba511a8dbe7c72611c605). This is the site source used for the latest recorded deployment, not the latest library implementation or documentation head. Its code coalesces first-person pointer-look DOM updates to one animation frame and removes the unused duplicate pointer listener; Pages regression assertions cover the coalesced input path.
- **Build/test/package:** exact-candidate [run #49193625060](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49193625060) passed .NET 10 restore, Release build, full solution tests with coverage, NuGet pack, packaged documentation/API-guide checks, and clean-consumer install/build. The `publish_nuget` job was skipped.
- **Package artifact:** `protocol-ai-nuget-package`, artifact ID `16709112242`, 2,514,558 bytes, SHA-256 `011ee6718e56f281d5ddd41149ca07b47e80dd43c4dd4b8c110f7c28d227b8ad`. **Test artifact:** `protocol-ai-test-results`, artifact ID `16708957578`, 72,840 bytes, SHA-256 `c5f6e896f6218c9990fa63195c3045aeff901bb34440c0795054a324c5990f41`. These are CI artifacts, not published packages.
- **Sith policy:** exact-candidate [run #49193625098](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49193625098) passed. The permanent branch inventory remains exactly `development` + `master`.
- **Pages deployment:** [run #49193625686](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49193625686) passed .NET build/tests, all static Observatory assertions, inline JavaScript syntax validation, exact-source provenance stamping, artifact upload, and deployment. Deployed Pages source: [`e58550944230b6232d9ba511a8dbe7c72611c605`](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/e58550944230b6232d9ba511a8dbe7c72611c605). Artifact `github-pages` ID `16708489457`, 18,129 bytes, SHA-256 `efce3d39de285bb85a6952076e4df0a6f27ad835d2316acdf9819c30aa35febb`. Live route: [ProtocolAi Identity & Event Observatory](https://trentbest.github.io/TheSingularityWorkshop.ProtocolAi/).
- **Visitor experience:** the silent five-beat arrival enters a first-person WebGL warehouse aisle. Six semantic bays have distinct physical exhibits: vocabulary ledger, qualified protocol/symbol address, literal-preservation vault, invalid-reference quarantine, correlated event chain, and host-authority threshold. Station inspection links are stamped at Pages build time to the exact deployed source revision and point to the implementation and focused tests.
- **Performance contract:** WebGL is rendered on demand with a bounded drawing buffer; pointer-look state changes now schedule at most one DOM/world update per animation frame. The duplicate unused pointer listener was removed. Pages CI asserts the coalesced input path and syntax-checks the inline script. This is a code-level reduction in redundant work, not a measured FPS/frame-time result.
- **Evidence boundary:** the scene and C# snippets are pedagogical/source-linked aids, not live .NET execution, registry, inventory, event broker, telemetry, producer authentication, or host authorization. The local .NET 10 playground remains the executable library demonstration. Deployment and automated checks passed; no human visual/device acceptance is claimed. A direct live-route fetch was unavailable to the inspection tool.
- **Domain contracts:** the current source-backed EventEnvelope v1 fixture manifest is revision 1.4.0 with 17 portable scenarios covering all nine typed event kinds. The last deployed Pages artifact still displays revision 1.3.0 / 12 scenarios; the updated site source has not been deployed. Typed payload deserialization enforces the 196,608 UTF-16-character pre-parse bound. Host-side durable delivery, deduplication, replay, trust, authorization, and execution remain consumer obligations.
- **Cross-repository evidence:** AnyApp's `WorkshopSemanticExchange` vocabulary integration is source-verified and now has focused consumer tests in `AnyAppRuntimeTests.cs`: known symbol resolution, a protocol-known but grammar-unadmitted symbol, unknown/foreign intent rejection, manifest admission/rejection, and JSON round-trip. These tests prove vocabulary/grammar boundary behavior only; they do not prove ProtocolAi EventEnvelope or ProtocolPayloadJson consumption, producer trust, authorization, or execution. CiAi, GrammarAi, CommandAi, and FSM_Execution host-side event-envelope conformance remains open; see [DOMAIN_INTEGRATION_DECISIONS.md](DOMAIN_INTEGRATION_DECISIONS.md) and [CROSS_REPOSITORY_EVENT_CONFORMANCE.md](CROSS_REPOSITORY_EVENT_CONFORMANCE.md).
- **Publication:** no NuGet package was published. The candidate remains alpha; publication is exclusively owner-authorized.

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

- [x] Run a clean .NET 10 restore, Release build, and full test suite on the implementation candidate; record exact results and commit. Candidate `0cea3c0abf4ca6ef23dde1d46740f94345cb6e59` passed build, tests with coverage, package creation, packaged API-guide assertions, and clean-consumer installation in [run #48471629861](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/48471629861), with Sith policy in [run #48471629836](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/48471629836). The earlier documentation checkpoint `823752092da2f94ddf15993b28ec7d868e1427c2` passed exact-head build/test/package/consumer validation in [run #47702008019](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/47702008019) and Sith policy in [run #47702008108](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/47702008108); it is retained here as historical evidence, not the current checkpoint.
- [ ] Browser-test the playground's primary flow, invalid-reference path, reset/step behavior, and /hello route.
- [ ] Check every public API against its tests and XML documentation: null handling, empty inputs, exception types, duplicate names/IDs/values, ordinal matching, numeric overflow, and wrong-protocol references.
- [x] Review ProtocolPayloadJson for malformed shapes, missing fields, unknown fields, integer overflow, duplicate properties, size/count bounds, and round-trip compatibility; the named tests and [wire-contract guide](PROTOCOL_PAYLOAD_JSON.md) cover these cases.
- [x] Bound direct typed EventEnvelope payload deserialization to the same 196,608 UTF-16 character maximum enforced by the envelope constructor; the pre-parse regression test and `ProtocolEventPayloads.md` document this invariant.
- [x] Inspect generated NuGet package contents: README, MIT license, the `net10.0` target, API/theory Markdown guides, XML docs, and intentional docs/images were present; the package declared no runtime dependencies. The package was independently unpacked and hashed. The separate symbols/source-package policy (`.snupkg`) remains an explicit decision.
- [ ] Reconcile install instructions with the actually published NuGet version. The development project declares 0.1.0-alpha.3; this does not prove the same version is published.
- [x] Keep NuGet publication disabled until explicitly authorized; the workflow publish job is hard-disabled (`if: false`) and remains skipped in exact-head runs.

### P1 — consumer truth and navigation

- [x] Refreshed the [ecosystem usage map](ECOSYSTEM_USAGE_MAP.md) against active source, API calls, and tests; it distinguishes AnyApp's vocabulary integration from event-envelope transport.
- [x] AnyApp is the strongest confirmed host example: [`WorkshopSemanticExchange.cs`](https://github.com/TrentBest/AnyApp/blob/development/WorkshopSemanticExchange.cs), [`AnyApp.csproj`](https://github.com/TrentBest/AnyApp/blob/development/AnyApp.csproj), and [`AnyAppRuntimeTests.cs`](https://github.com/TrentBest/AnyApp/blob/development/tests/TheSingularityWorkshop.AnyApp.Tests/AnyAppRuntimeTests.cs) establish the package/source boundary, protocol identity, grammar admission, negative cases, and manifest propagation. The test suite does not claim host authorization or event transport.
- [ ] GrammarAi references qualified symbols through GrammarProtocolReference; document this as a lightweight identity seam, not a mandatory package dependency.
- [ ] FSM_UserIO carries SemanticIntent and optional ProtocolId. Explain why the primitive boundary is useful and why FSM_UserIO should not depend upward on ProtocolAi.
- [ ] FSM_COS is an indirect carrier through FSM_UserIO, not a reason for a direct ProtocolAi dependency.
- [x] Verified WebPage's composition-level example in [WorkshopCompositionTests.cs](https://github.com/TrentBest/WebPage/blob/master/SingularityHub.Tests/WorkshopCompositionTests.cs): it composes ProtocolAi and GrammarAi through FSM_COS and tests the resulting exchange/dependency closure. This is composition-level use, not proof that the WebPage application project directly references the ProtocolAi package.
- [x] Identified the parallel in-repository implementation in The/Architect/Workshop/Ai/ProtocolAi.cs. It is used by the Architect terminal and is not the ProtocolAi NuGet API; a deliberate migration/interop decision remains open.
- [x] AnyApp's confirmed vocabulary integration now has linked implementation and focused test evidence in the [ecosystem usage map](ECOSYSTEM_USAGE_MAP.md). Apply the same evidence standard before promoting additional consumers.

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
- [x] Portable EventEnvelope v1 JSON fixtures with a versioned manifest and stable scenario IDs for independent consumers. Revision `1.4.0` contains 17 scenarios, including valid typed JSON examples for all nine v1 event kinds plus malformed-envelope, malformed-payload, provenance, idempotency, timestamp, and causal-metadata negatives. Vocabulary/payload golden fixtures remain a separate candidate only if a real second consumer needs them.
- [ ] A hosted executable browser playground so readers can try the .NET library without installing the SDK. The current GitHub Pages Observatory is deployed, but remains a static pedagogical fixture; it is not the executable playground.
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

The previous baseline was `0cea3c0abf4ca6ef23dde1d46740f94345cb6e59`, with build/package run #48471629861, Sith run #48471629836, and a validated Pages artifact whose deployment was skipped. A later docs snapshot `d5d986f1d05b3502d5d309e2abde75c71427d549` also passed build/package run #47702008019 and Sith run #47702008108. These remain historical evidence and are superseded for implementation verification by the 2026-12-13 exact-head snapshot above.

This historical checkpoint predates the current deployment and inspectable station exhibits. The current Pages source and deployment evidence are recorded in the snapshot at the top of this document; host-side interoperability remains a separate consumer-repository obligation.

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


## Inspectable warehouse contract exhibits (2026-12-13)

The six first-person stations now expose an inspectable contract trace rather than prose alone. Each station renders a concise implementation-shaped C# excerpt and links directly to its source file and a focused test file at the source revision used to author the exhibit (cde8297c195e13ef9c1cdb409f4dd9b00f15a527). The examples are pedagogical excerpts; the browser does not execute the .NET package.

| Station | Implementation surface | Test evidence |
|---|---|---|
| Define | `ProtocolBuilder` → immutable `ProtocolDefinition` | `ProtocolDefinitionTests` |
| Address | `ProtocolDefinition.Reference` → qualified `ProtocolReference` | `ProtocolDefinitionTests` |
| Preserve | `ProtocolValue.FromLiteral` and literal resolution | `ProtocolResolutionTests` |
| Reject | `ProtocolDefinition.Validate` checks payload ownership and symbol membership | `ProtocolResolutionTests` |
| Correlate | `ProtocolTypedEventEnvelope.Create` binds typed payload and event kind; provenance remains a claim, not authentication | `ProtocolEventContractConformanceTests` |
| Handoff | Event contracts stop short of producer authentication and host authorization/execution | `ProtocolEventEnvelopeTests` |

The Pages workflow now statically asserts the presence of the contract-trace panel, source/test links, and representative API excerpts. This strengthens the evidence chain without presenting static snippets as live telemetry or runtime execution.
