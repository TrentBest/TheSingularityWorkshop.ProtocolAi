<!   The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# ProtocolAi — Implementation and Documentation Roadmap

Purpose: living, evidence-based checklist for bringing implementation, tests, examples, and documentation to Workshop standard.

Status discipline: checked means verified in source/tests or by reproducible command. Design intention is not implementation evidence. Do not publish merely because a checklist section is complete.

## Release readiness
- **Latest development documentation checkpoint (2026-12-15):** [`def3bba47d75d189c943224b6d754f7090e4c71f`](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/def3bba47d75d189c943224b6d754f7090e4c71f), following audit checkpoint [`b3796dae383f97c0440b5936c092a15e943ed258`](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/b3796dae383f97c0440b5936c092a15e943ed258). Exact-commit Build/Test/Package [#824](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49492384140) and Sith Policy [#477](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49492384106) passed for the audit checkpoint; Build/Test/Package [#825](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49492389435) and Sith Policy [#478](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49492389440) passed for the roadmap checkpoint. The workflows passed .NET 10 restore, Release build, full solution tests with coverage, package creation, packaged documentation/API-guide checks, and clean-consumer install/build; NuGet publication was skipped. The source fixture manifest is revision `1.4.0` with 17 scenarios. Pages source [`6848c9e12d20552ea8ba4eaedac4a68c0b7d2eee`](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/6848c9e12d20552ea8ba4eaedac4a68c0b7d2eee) was deployed by Pages run [#59](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49470464245); that is a distinct site candidate, not the latest library/docs candidate. No human browser/device acceptance is claimed. Branch inventory remains exactly `development` + `master`. NuGet publication remains owner-controlled.
- **Release-ready means:** coherent public contract, tested behavior, buildable examples, source-aligned docs, verified CI/package metadata, and explicit limitations.
- Publication authorization is separate from readiness.

## Current implementation checkpoint — 2026-12-15

This section supersedes the older progress percentages below as the current source map. The numbered checklists remain audit prompts: an unchecked item means its exact guarantee still needs evidence, not that all adjacent implementation is absent.

### Implemented and source/test-backed

- **Vocabulary definition:** `ProtocolBuilder` creates immutable `ProtocolDefinition` snapshots from application-assigned non-zero protocol/symbol IDs. Symbol IDs, names, and values are unique within a definition; name/value lookup is ordinal and case-sensitive. The builder can continue changing after `Build()` without mutating an earlier snapshot.
- **Identity and resolution:** `ProtocolReference` carries both `ProtocolId` and `SymbolId`. Definition lookup/decode rejects wrong-protocol or undefined references. A bare `ProtocolValue` symbol reference contains only a symbol ID; its originating protocol cannot be verified in isolation. Use a `ProtocolPayload` and definition validation when ownership must be checked.
- **Unknowns and payloads:** unknown non-empty strings remain explicit literals; no ID is minted. Payload values preserve order and the payload records its protocol identity. Empty/whitespace literals, default uninitialized values, malformed references, and resource-limit violations are rejected. The unavoidable default `ProtocolValue` struct value also throws `InvalidOperationException` from `ToString()` rather than returning a runtime null. Matching is exact; no case folding or Unicode normalization is applied.
- **Compatibility:** `CompareCompatibility` permits additive symbols while reporting protocol-ID changes, removed IDs, or changed name/value assignments as incompatible. This is a structural comparison, not proof that application meaning or host behavior is unchanged.
- **JSON representation:** `ProtocolPayloadJson` provides a dependency-free payload wire representation with bounded pre-parse input. JSON is a representation, not a transport, persistence, broker, or provider integration.
- **Typed event contracts:** EventEnvelope v1 defines typed event-kind/payload associations, correlation and causal metadata, command idempotency fields where required, and provenance claims. The checked-in fixture manifest is revision 1.4.0 with seventeen portable scenarios, including valid typed examples for all nine v1 event kinds. A claim in an envelope is not producer authentication or proof that referenced evidence is true.
- **Executable examples:** the .NET 10 QuickStart and local Playground are distinct from the static Pages experience. Label examples as Verified only where their current source and tests are exercised by CI; browser snippets in Pages are illustrative and not compiled .NET execution.
- **Pages observatory:** six first-person bays now have distinct WebGL contract props—vocabulary ledger, qualified address pair, literal-preservation vault, invalid-reference quarantine, correlated event chain, and host-authority threshold. Inspection links are stamped at Pages build time to the exact source revision, with focused source/test targets. The site is a pedagogical scene, not live runtime telemetry or an event broker.
- **Latest deployment evidence:** the Cartography of Meaning candidate `6848c9e` was successfully deployed by Pages run [#59](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49470464245), artifact [16850825328](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49470464245/artifacts/16850825328), SHA-256 `ea4d295e4e589802f329e23b46fd4efa4be5a4808b31110dbdfc5ec449ceb1bd`. Deployment success is confirmed by GitHub Actions; independent human desktop/mobile acceptance remains open.
- **Observatory performance:** the WebGL scene uses coalesced on-demand rendering instead of a permanent animation loop. Player/camera changes, resize, tab visibility restoration, and graphics-context recovery request a frame; idle scenes do not continuously redraw. Antialiasing is disabled for the low-poly scene, device pixel ratio is capped at 1.35, and the drawing buffer is capped at approximately 2.2 megapixels. Pointer-look input now coalesces DOM/world updates to one animation frame and removes the unused duplicate pointer listener. Pages CI checks for both render and input coalescing contracts and validates inline JavaScript syntax. This is a code-level performance improvement; no FPS/frame-time benchmark or human device acceptance is claimed yet.

### Explicitly outside this package

Provider SDKs and model calls; prompt orchestration; grammar composition; command proposal semantics; ID allocation policy; durable persistence; network transport; producer authentication; broker delivery/retry/replay; host authorization and approval; and side-effect execution. These remain with the application or owning Workshop packages.

### Evidence still required

1. [x] Consumer-side positive and negative tests for AnyApp's `WorkshopSemanticExchange` integration are present in `AnyAppRuntimeTests.cs`: known symbol resolution, known-but-unadmitted symbol, unknown/foreign intents, manifest admission/rejection, and JSON round-trip. This closes the vocabulary/grammar consumer-test gap, not host-side event-envelope conformance.
2. Version-pinned host conformance evidence for event-envelope consumption in CiAi, GrammarAi, CommandAi, and the actual FSM_Execution/host boundary. ProtocolAi's local fixture tests do not prove delivery, deduplication, replay, causal ordering, producer trust, authorization, or execution.
3. Human desktop/mobile browser acceptance of the live warehouse: visual composition, lighting, camera/movement, station targeting, responsive behavior, keyboard and screen-reader usability. Automated syntax/static checks are not visual acceptance.
4. A deliberate release review of public API compatibility, package version, published-feed state, and owner-controlled release authorization. A passing pack/consumer workflow does not authorize NuGet publication.

## 00 — Definition of done
- [ ] Audit source tree, public API, tests, examples, project files, workflows, package metadata, and current NuGet artifact.
- [ ] Map every public type/member to purpose, invariants, validation, exceptions, and tests.
- [ ] Mark roadmap items implemented, missing, intentionally out of scope, or awaiting a decision.
- [ ] Ensure README claims and diagrams match source behavior.
- [ ] Label examples verified, source-shaped, or conceptual.
- [ ] Run restore, Release build, tests, coverage workflow, pack, and quickstart.
- [ ] Verify links, badges, package versions, license, and branch references.
- [ ] Keep master and development as the only maintained branches.
- [ ] Keep provider SDKs, credentials, network transport, and model execution outside this core.

## 01 — Product contract and conceptual model
- [ ] Define ProtocolAi as application-owned semantic identity and deterministic vocabulary resolution.
- [ ] Distinguish semantic identity from syntax/schema, grammar, authorization, and execution.
- [ ] Define protocol, symbol, identity, name, value, reference, literal, payload, encode, decode, resolve, validate, and describe.
- [ ] State ownership invariant: application owns domain meaning; ProtocolAi owns protocol identity and deterministic mapping.
- [ ] State the determinism boundary; do not claim model or host interaction is deterministic.
- [ ] Document unknown literals separately from malformed or foreign references.
- [ ] State that integer identity is not authorization or proof of semantic correctness.
- [ ] Maintain non-goals: inference, prompt management, provider SDKs, transport, execution, persistence, ID allocation policy, and grammar compilation unless separately decided.

## 02 — Protocol definition and symbol identity
- [ ] Audit ProtocolBuilder, ProtocolDefinition, ProtocolSymbol, constructors, and public methods against source.
- [ ] Define valid protocol IDs, symbol IDs, names, and values; decide zero/negative/duplicate/blank/null behavior.
- [ ] Verify duplicate ID and duplicate name/value behavior; prevent ambiguity or specify it explicitly.
- [ ] Verify built definitions are immutable and builder mutation cannot affect them.
- [ ] Verify lookup and equality semantics for protocol and symbol identities.
- [ ] Document whether identity is scoped by protocol ID, definition instance, version, or combination.
- [ ] Specify culture, case-sensitivity, Unicode, whitespace, and normalization rules.
- [ ] Decide whether aliases are supported; otherwise document their absence.
- [ ] Define canonical symbol ordering independent of dictionary enumeration.
- [ ] Ensure failures provide actionable exceptions or structured validation results.

## 03 — Encode, decode, resolve, and payload validation
- [ ] Inventory ProtocolValue, ProtocolReference, ProtocolPayload, Encode, Decode, Resolve, and Validate.
- [ ] Specify literal preservation, ordering, null handling, empty payloads, and repeated values.
- [ ] Test known values, unknown literals, duplicate inputs, empty strings, Unicode, and mixed sequences.
- [ ] Validate protocol identity before resolving references.
- [ ] Reject undefined symbols and references scoped to another protocol.
- [ ] Ensure validation never partially mutates state or silently rewrites payloads.
- [ ] Document fail-fast versus aggregate diagnostics.
- [ ] Define stable diagnostics for invalid IDs, missing symbols, malformed payloads, and cross-protocol references.
- [ ] Test promised round trips: encode → validate → resolve/decode.
- [ ] Ensure malformed external data cannot bypass validation via constructors or alternate paths.
- [ ] Define payload immutability and collection ownership.
- [ ] Test deterministic formatting and avoid hash-order dependence.

## 04 — Interoperability and representation
- [ ] Specify canonical in-memory contracts separately from any wire representation.
- [ ] Label payload formatting implementation-specific unless stable wire compatibility is explicitly promised.
- [ ] Define versioning before promising long-term wire compatibility.
- [ ] Define serialization requirements: ordering, escaping, encoding, malformed input, and round trips.
- [ ] Decide whether serialization belongs here or in FSM_Serialization; avoid duplicate responsibilities without a decision.
- [ ] Define protocol comparison/fingerprinting if needed, without conflating ID equality and definition equality.
- [ ] Define compatibility rules; mark negotiation/version migration future work until implemented.
- [ ] Ensure GrammarAi can reference protocol identities without owning or copying domain meaning.
- [ ] Verify AnyApp, FSM_UserIO, and ecosystem integration links against source and branch paths.

## 05 — Robustness, security, and resource behavior
- [ ] Treat payloads and model output as untrusted input.
- [ ] Ensure references never grant authorization or trigger side effects.
- [ ] Test large payloads/vocabularies and document limits.
- [ ] Check integer overflow, pathological strings, duplicate-heavy input, and malformed references.
- [ ] Confirm no network access, provider secret handling, dynamic code execution, or hidden global mutable state.
- [ ] Document thread-safety only where source and tests establish it.
- [ ] Avoid performance claims without reproducible measurements.
- [ ] Add property/fuzz-style tests for arbitrary strings and reference combinations where practical.

## 06 — Testing strategy
- [ ] Map every public member and validation rule to tests.
- [ ] Add positive, negative, boundary, and regression tests for builders, definitions, symbols, references, payloads, and resolution.
- [ ] Test deterministic descriptions and output order.
- [ ] Test round trips and cross-protocol rejection.
- [ ] Test immutability and builder isolation.
- [ ] Test culture invariance where behavior should be culture-independent.
- [ ] Ensure tests do not depend on order or machine-local settings.
- [ ] Verify coverage includes production assembly and meaningful public behavior.
- [ ] Run Release tests and record actual results; badges are not proof.

## 07 — Examples and living demonstrations
- [ ] Verify QuickStart against current source and package version.
- [ ] Provide minimal first-minute demo with exact expected output.
- [ ] Demonstrate vocabulary definition, known-value encoding, literal preservation, decode/resolve, validation failures, and mixed payloads.
- [ ] Show multi-protocol use only if supported; otherwise label as future concept.
- [ ] Add a source-aligned protocol lifecycle diagram.
- [ ] Distinguish implemented paths from future paths in every visual.
- [ ] Keep assets version-controlled, accessible, legible in dark/light themes, and captioned.
- [ ] Add troubleshooting based on real errors.

## 08 — Documentation set
- [ ] Align README with Workshop sequence: ✳️ 00 identity, money-shot visual, 🟦 01 What, 🟣 02 Why, 🩵 03 How, 🟢 04 See it in a minute, 🟪 05 docs/theory.
- [ ] Keep README a concise map.
- [ ] Audit CONSUMING.md, EXAMPLES.md, THEORY.md, REFLECTION.md, AI_EXCHANGE.md, ECOSYSTEM_INTEGRATION.md, and ECOSYSTEM_USAGE_MAP.md for accuracy and overlap.
- [ ] Add/maintain architecture and API contract references mapping public members to guarantees and tests.
- [ ] Add development/verification guide and reader-oriented documentation index.
- [ ] Explain known identity vs unknown literal vs invalid reference for non-coders, including limits of the analogy.
- [ ] Separate current source, released package, intended architecture, and future work.
- [ ] Keep hallucination-reduction claims hypothetical absent controlled empirical evidence.
- [ ] Verify links, paths, commands, frameworks, badges, package versions, and footer.

## 09 — Package, CI, and release gate
- [ ] Verify target frameworks, package ID/version, dependencies, nullable settings, analyzers, XML docs, license, repository metadata, and packed README.
- [ ] Verify development dependency/artifact behavior and release dependency behavior.
- [ ] Verify branch triggers, permissions, coverage upload, trusted publishing, and publish gates.
- [ ] Prove ordinary development CI cannot accidentally publish.
- [ ] Run restore, Release build, tests, coverage, pack, and package-content inspection.
- [ ] Test packed package from a clean consumer project.
- [ ] Distinguish latest published version from source version.
- [ ] Verify release notes explain contract changes and breaking changes.
- [ ] Mark 100% only with evidence for every release criterion; publication is a separate explicit action.

## 10 — Decisions to resolve, not silently assume
- [ ] Are protocol and symbol IDs caller-assigned, or is a separate allocator warranted?
- [ ] Is symbol identity stable across protocol revisions, and what compatibility is promised?
- [ ] Does canonical serialization belong here or in a separate layer?
- [ ] Should validation aggregate errors or stop at first failure?
- [ ] Are aliases, namespaces, localized labels, or multiple textual forms required?
- [ ] What limits should apply to payload length and vocabulary size?
- [ ] What minimum contract is needed for GrammarAi and clipboard-based exchange?
- [ ] Which interoperability claims can be proved by a working consumer?

## Progress log
| Date | Change | Evidence | Readiness |
|---|---|---|---|
| 2026-10-18 | Initial roadmap created after reviewing README, theory, and shared documentation standard. Full source/test/CI audit remains outstanding. | [README](../README.md) · [Theory](THEORY.md) · [Documentation Standard](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/master/DOCUMENTATION_STANDARD.md) | 35% |
| 2026-10-19 | Began source-level audit of `ProtocolDefinition`, payload JSON transport, project metadata, test suites, and CI. Confirmed existing unit coverage for encoding, ownership, duplicate definitions, round-trip JSON, and rejection paths. | [ProtocolDefinition.cs](../ProtocolDefinition.cs) · [JSON tests](../tests/ProtocolAi.Tests/ProtocolPayloadJsonTests.cs) · [CI workflow](../.github/workflows/build.yml) | 38% |
| 2026-10-19 | Fixed cross-line/control-character escaping in deterministic descriptions and rejected default/uninitialized `ProtocolValue` instances in direct resolution and payload validation. CI run 190 passed build, tests, coverage upload, pack, and artifact upload. Inspection of run 191 package exposed missing packaged Markdown guides and duplicated `docs/images` path prefixes; updated pack metadata to include docs and preserve asset paths. Rebuild and artifact inspection remain pending. | [ProtocolDefinition.cs](../ProtocolDefinition.cs) · [Protocol tests](../tests/ProtocolAi.Tests/ProtocolDefinitionTests.cs) · [Workflow run 191](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/39185503961) · [Project file](../TheSingularityWorkshop.ProtocolAi.csproj) | 38% |
| 2026-10-19 | Added a CI package-content assertion after pack: fail if no Markdown guide is present under `docs/` or if the duplicated `docs/images/docs/images/` prefix returns. The latest workflow edit is committed; successful execution and rebuilt artifact inspection are still required before readiness changes. | [Build workflow](../.github/workflows/build.yml) · [Project file](../TheSingularityWorkshop.ProtocolAi.csproj) | 38% |
| 2026-10-19 | Pinned all six external GitHub Actions references to upstream-verified immutable commit SHAs. The resulting development workflow run passed build, tests, coverage upload, pack, packaged-documentation-path checks, clean-consumer installation, and artifact upload; the NuGet publish job was skipped. Release authorization remains separate. | [Pinned workflow commit](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/d63e022e5ead7099e2eb8562e76d320d02a093e6) · [CI run #39334899306](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/39334899306) · [Build workflow](../.github/workflows/build.yml) | 65% |

| 2026-12-06 | Documentation follow-up expanded the domain audit and roadmap after the implementation candidate. Exact documentation snapshot `d5d986f1d05b3502d5d309e2abde75c71427d549` passed build/test/package/clean-consumer validation and Sith policy; Pages was not retriggered because site/workflow paths were unchanged. The earlier Pages artifact result remains tied to implementation candidate `fff9de24e95d0e6bb22dee50afe5bd61169f568e`. | [Documentation snapshot](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/d5d986f1d05b3502d5d309e2abde75c71427d549) · [Build/package #47702008019](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/47702008019) · [Sith #47702008108](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/47702008108) · [Earlier Pages artifact #47691424890](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/47691424890) | Validated documentation snapshot; release not authorized |\n| 2026-12-06 | Expanded ProtocolAi into two explicitly documented contract surfaces (application-owned vocabulary identity and typed EventEnvelope v1 exchange), added source-linked public API guides and package inclusion assertions, corrected legacy `FSM_Foundry` references to `FSM_Execution`, and expanded the static Observatory with a silent five-beat arrival, six stations, correlation/provenance readout, Jazz Hands signature, and build-time exact-source provenance. Exact current development-head build/package and Sith checks passed; the Pages artifact checks and upload passed with deployment skipped. NuGet publication also skipped. Browser behavior and live deployment remain unverified. | [Development head](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/fff9de24e95d0e6bb22dee50afe5bd61169f568e) · [Build/package #47691570398](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/47691570398) · [Sith #47691570401](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/47691570401) · [Pages artifact #47691424890](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/47691424890) | Validated development candidate; release not authorized |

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
