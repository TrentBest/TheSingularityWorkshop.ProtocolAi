<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" />
  </a>
</p>

# Cross-Repository Event Conformance Plan

**Status:** ProtocolAi local conformance is green; CiAi has executed all 20 portable fixture expectations on exact pinned source, and its exact-head contract verification is green. Live-provider evidence verification remains failing; GrammarAi, CommandAi, and host interoperability remain open.  
**Protocol baseline:** ProtocolAi event envelope schema v1 and typed payload contracts.

## Purpose and ownership

This plan turns the ProtocolAi v1 envelope into verifiable interoperability evidence across CommandAi, GrammarAi, and CiAi. It deliberately separates the wire contract from host behavior.

- **ProtocolAi:** versioned envelope, typed payload/event-kind mapping, correlation, idempotency fields, provenance shape, validation rules, and shared conformance fixtures.
- **CiAi:** authoritative CI run/evidence identity and verdict; exact candidate/workflow/evidence verification.
- **CommandAi:** command proposal/outcome semantics and idempotency of command effects.
- **GrammarAi:** structural representation and validation of observer/predicate/action proposals; it does not establish evidence truth.
- **Host / FSM_Execution:** producer trust, durable inbox/outbox, delivery/retry, deduplication, replay, causal ordering, authorization, and execution.

ProtocolAi must not grow a workflow engine, CI evaluator, identity provider, durable message broker, or authorization layer to make these tests pass.

## Shared conformance fixture set

ProtocolAi should publish source-controlled, deterministic JSON fixtures (or equivalent test builders) for:

1. Valid v1 envelope for each supported event kind.
2. Valid typed payload paired with its matching event kind.
3. Kind/payload mismatch.
4. Unsupported schema identifier/version.
5. Missing or default timestamp; malformed IDs; oversized envelope/payload.
6. Duplicate JSON properties at envelope and nested payload levels.
7. Invalid/missing candidate provenance and invalid evidence digest.
8. Gate transition with missing/non-positive causal revision.
9. Downstream notification whose payload and envelope causal revisions disagree.
10. Command outcome without idempotency key.
11. Unknown/incomplete evaluation and failed/cancelled source outcome.
12. Duplicate message ID with same content and same ID with conflicting content.

Fixtures must be version-pinned, deterministic, and safe to reuse across repositories. Each host records the ProtocolAi contract version and fixture-set revision it tested.

**Current shared fixture pack:** revision `1.6.0`, 20 manifest scenarios. It now includes valid portable typed examples for all nine v1 event kinds (the three command outcome kinds are separate fixtures), alongside malformed-envelope, malformed-payload, metadata, and schema-version rejection cases. The test suite verifies each newly added valid fixture against its exact typed payload contract. The pack proves ProtocolAi parsing and kind/payload pairing only; it does not prove producer trust, evidence authenticity, delivery, deduplication, replay, or host authorization.

## Host integration matrix

| Host | Producer/consumer path | Required proof | Owning responsibility |
|---|---|---|---|
| CiAi | CI completion/evidence → typed source event and evidence-bound evaluation/gate inputs | Event identifies repository, candidate ref/SHA, event SHA, tested checkout SHA, workflow-definition SHA, run/attempt, job, evidence reference/digest; host rejects evidence that does not match the exact candidate and workflow | CI truth, artifact retrieval/digest verification, gate predicate evaluation |
| GrammarAi | Observer registration/predicate/action proposal → validated structural representation | Version-pinned grammar accepts valid bounded structures; rejects unknown IDs, malformed roles/slots, scope/version mismatch, missing evidence fields, and unsafe/unbounded expressions; unknown remains distinct from false/true | Grammar structure/type/cardinality validation; no evidence verdict |
| CommandAi | Command proposal → accepted/rejected/completed outcome envelopes | Proposal identity is correlated; outcomes use stable idempotency key; same-key/same-command retry returns recorded outcome; same key with different command is rejected; rejection cannot be mistaken for completion | Command identity, outcome lifecycle, effect idempotency |
| FSM_Execution / host | Registration, event delivery, gate transitions, downstream notification | Durable inbox/outbox; at-least-once delivery; same-ID/same-digest dedup; identity collision quarantine; monotonic revisions; causal-gap buffering/replay; stale transition rejection; notification triggers local reevaluation only | Trust, delivery, durable state, replay, causal ordering, authorization, execution |

## Minimum end-to-end scenarios

### A. Exact-candidate success

1. CiAi produces a successful build/test evidence record for candidate SHA A.
2. The host authenticates the producer, retrieves the evidence, verifies its digest and workflow identity, and checks that the evidence is for SHA A.
3. A typed source event and evaluation are correlated to the exact candidate and evidence.
4. A gate transition advances the gate revision only after the host's predicate succeeds.
5. A downstream notification identifies that exact gate transition and prompts the consumer to reevaluate its own prerequisites.

Expected: the host records a satisfied gate for SHA A only. ProtocolAi serialization success alone is never sufficient.

### B. Failure, cancellation, and incomplete evidence

Exercise failed and cancelled source outcomes, missing artifacts, digest mismatch, wrong checkout SHA, wrong workflow-definition SHA, and Unknown/Incomplete evaluation.

Expected: diagnostics remain observable, but none can produce a satisfied gate or authorize a command.

### C. Duplicate and conflicting delivery

Deliver the same message ID and canonical digest twice; then deliver the same ID with altered content. Repeat a command with the same idempotency key and same command identity, then reuse that key for a different command.

Expected: identical delivery is acknowledged without repeating effects; identity collision is quarantined; idempotent command retry returns the recorded outcome; conflicting key reuse is rejected.

### D. Delayed, stale, and out-of-order transitions

Deliver revision 3 before revision 2; deliver a delayed revision 1 after revision 3; deliver two different transitions claiming revision 3; then deliver a later invalidation followed by an older satisfied transition.

Expected: gaps remain pending until continuity is established; stale transitions cannot overwrite newer state; same-revision conflict fails closed; invalidation cannot be undone by delayed older success.

### E. Schema evolution

Test a reader against supported v1 fixtures and unknown future schema identifiers/versions. Confirm additive optional fields are ignored only where v1 compatibility rules permit. Confirm changed meanings or enum semantics require an explicit new schema version and reader rollout before producer rollout.

Expected: unsupported versions are rejected as non-success; no consumer guesses or silently upgrades payload meaning.

## Evidence required from each repository

Each host integration should provide:
- repository, commit SHA, and CI run URL;
- ProtocolAi schema version and fixture-set revision;
- exact fixture/scenario identifiers executed;
- test result and machine-readable report/artifact;
- explicit pass/fail for each host-owned obligation;
- any exclusions, known gaps, and follow-up issue links.

A passing ProtocolAi unit/conformance suite proves only the library's local contract behavior. It does not close the host integration criteria.

## Sequencing

1. Freeze the ProtocolAi v1 fixture inventory and make fixtures easy for hosts to consume without introducing unnecessary package dependencies.
2. Run the host-specific matrix in CiAi, GrammarAi, and CommandAi using their existing test frameworks and dependency boundaries.
3. Implement or verify durable delivery/replay behavior in the host/FSM_Execution that actually owns it.
4. Collect exact commit/run evidence and review mismatches with the owning repository.
5. Update ProtocolAi issue #13 only when all required host evidence is available and reviewed.

## Executable local coverage and portable fixtures

The local suite retains deterministic in-code tests for broad contract coverage and now also includes a checked-in, transport-neutral JSON fixture set:

- Fixture directory: `tests/ProtocolAi.Tests/Fixtures/EventEnvelopeV1/`
- Fixture manifest: `manifest.json`
- Fixture-set revision: `1.6.0` (20 portable scenarios; all nine typed v1 event kinds represented)
- Stable scenario IDs are declared in the manifest and asserted by `PortableEventEnvelopeFixtureTests`.

| Contract area | Executable tests / fixtures |
|---|---|
| Every typed v1 event kind and typed payload round-trip | `ProtocolEventContractConformanceTests.Every_typed_event_contract_round_trips_through_its_envelope` |
| Command outcome kind/payload agreement | `ProtocolEventContractConformanceTests.Command_payload_outcome_must_match_the_envelope_event_kind` |
| Envelope shape, schema/version, required fields, timestamps, provenance, causal metadata, limits, duplicate properties, and extension behavior | `ProtocolEventEnvelopeTests` |
| Payload required fields, enum behavior, event-kind pairing, typed causal metadata, and source/notification contracts | `ProtocolEventPayloadTests` |
| Portable source event, command completion, valid gate transition, valid downstream notification, unsupported schema version, kind/payload mismatch, nested and outer duplicate properties, missing timestamp, missing gate causal revision, downstream notification envelope/payload revision mismatch, missing command idempotency key, malformed evidence digest, self-causation, and self-supersession | `PortableEventEnvelopeFixtureTests` |

The fixture set is a portable baseline, not the complete negative/edge-case inventory described above. Revision `1.6.0` contains 20 stable scenarios: valid typed examples for observer registration request/acknowledgement, source event, observer evaluation, gate transition, downstream notification, and command accepted/rejected/completed, plus representative malformed schema, duplicate-property, missing metadata, malformed provenance/digest, missing idempotency, and kind/payload mismatch cases. The tests verify every added valid fixture against its exact typed payload contract, reject the portable downstream-notification envelope/payload revision-mismatch fixture at the typed-reader boundary, and assert the manifest revision, scenario count, and unique IDs. Gate/downstream tests also verify positive causal revision, superseded-message metadata, envelope/payload revision agreement (including a portable negative mismatch fixture), shared work correlation and candidate SHA, and the downstream notification's causation link. Another repository can consume the JSON files directly and record this exact fixture-set revision; it does not need a ProtocolAi package reference merely to read the fixtures. Do not claim cross-repository conformance until host repositories report their own commit/run evidence.

For the operational-vocabulary decision and the explicit handler/execution boundary, see [Operational Vocabulary and Execution Boundary](OPERATIONAL_VOCABULARY_AND_EXECUTION_BOUNDARY.md).

## Current consumer evidence — 2026-12-18

CiAi development commit [`2d581d17968d80ac4468fbf23b2df79abe752f8b`](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/commit/2d581d17968d80ac4468fbf23b2df79abe752f8b) now has a bounded producer-side typed-envelope mapper and an exact ProtocolAi source checkout in its Cog integration workflow. The mapper is implemented in `GitHubActionsProtocolSourceEventMapper`; the integration project references the same `external/ProtocolAi` source used by CiAi, and the workflow checks out/verifies ProtocolAi commit `13e86c23c8eab6a33f3f124342b54598748e8756`. Cog Ecosystem Integration [#1234](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/actions/runs/50420352792) passed both the vertical contract and read-only live-provider evidence jobs. This supersedes the December 15 mutable-sibling-checkout limitation.

**Exact-head qualification:** CiAi Contract Verification [#1901](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/actions/runs/50420353015) on that same commit failed its harness gate because `CiWorkflowGrammarContractTests` still asserted the previous GrammarAi and ProtocolAi revisions (`2582362ad233faeffe82c2de28d464efffb0cda4` and `024ca3f2fac486d5aefa6f276c5203d5bdfe3bcf`) while the implementation constants and verified source pins were `028b1d1f707e3e0614c680d6fc4a556424e2e02a` and `13e86c23c8eab6a33f3f124342b54598748e8756`. A subsequent read of CiAi `development` shows those test literals corrected, but a successful exact-head full contract run has not yet been established. CiAi Exact Commit Evidence [#478](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/actions/runs/50420352874) also failed because its observer inspected the source workflow while that run was still in progress and therefore received an incomplete jobs snapshot; it is not evidence of a source-event mapper failure.

This is producer-side contract evidence only. It does not establish producer authentication, independent retrieval or verification of evidence bytes, durable delivery, deduplication, replay, causal ordering, host authorization, or execution. GrammarAi structural proposal validation, CommandAi command-outcome interoperability, and the FSM_Execution/host consumer boundary still need their own exact-revision evidence. See [CiAi issue #59](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/59) for the active consumer integration work.

## CommandAi outcome identity audit — 2026-12-15

A source comparison of the current ProtocolAi and CommandAi `development` branches found a concrete representation gap that must be resolved before claiming CommandAi consumer conformance:

- ProtocolAi `ProtocolCommandOutcome` requires a `proposalId`. It requires `commandId` for Accepted and Completed; Rejected currently requires a reason but permits `commandId` to be absent.
- CommandAi's enriched `CommandInstruction.CommandId` is a non-empty `Guid`. A `CommandProposal` is an ordered collection of instructions and currently has no proposal-level identity.
- The ProtocolAi fixture examples currently use string-shaped command IDs (for example `command-001`), not GUID-compatible values. The Rejected fixture omits `commandId`.

This is a contract decision, not a conversion ProtocolAi should guess. Before fixture or payload changes, the owners must settle whether each outcome identifies one atomic command or may reject an entire proposal before command assignment; how a multi-command proposal is correlated; whether proposal identity is carried by CommandAi or assigned/preserved by the host; and whether a rejection after assignment identifies the affected command. The follow-up is tracked in [CommandAi #1](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/issues/1) and [ProtocolAi #13](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/issues/13). The same ownership decision is summarized in [Domain Integration Decisions](DOMAIN_INTEGRATION_DECISIONS.md#commandai--event-boundary-where-needed-proposal-semantics-stay-local).

After that decision, CommandAi owns its proposal/command identity semantics and consumer tests; ProtocolAi owns alignment of the portable event payload and fixture examples with the agreed wire contract. Host-side idempotency enforcement, durable delivery/replay, producer trust, authorization, and execution remain host responsibilities. No package dependency is implied.

## Current acceptance state

- ProtocolAi v1 schema, typed payload contracts, and local validation/conformance tests: implemented and documented.
- CiAi producer-side typed source-event mapping: exercised by Cog Ecosystem Integration [#1234](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/actions/runs/50420352792), which checked out and verified the exact ProtocolAi source commit recorded above. This is producer-side evidence only.
- CiAi portable fixture consumption: all 20 manifest expectations executed successfully through the actual ProtocolAi envelope and typed-payload readers on CiAi `ca981fcba7f69bdacdd83efc64ae9e9e699a524e`; see the December 27 checkpoint below.
- CiAi exact-head contract verification: [run #1939](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/actions/runs/52034558097) passed both the cross-Cog/portable-fixture job and the contract/package validation job, including the isolated external package-consumer build. This is not a NuGet publication.
- CiAi Cog Ecosystem Integration [#1249](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/actions/runs/52034558044): vertical-contract job passed, but live-provider evidence verification failed. CiAi Exact Commit Evidence [#516](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/actions/runs/52034558151) also failed at its evidence-observation step. These are outstanding evidence-path failures, not fixture-reader failures.
- GrammarAi, CommandAi, and FSM_Execution/host consumer interoperability: not yet evidenced against the current ProtocolAi fixture revision 1.6.0.
- Host durable inbox/outbox, deduplication, replay, causal-gap buffering, and delivery guarantees: specified by ProtocolAi, but implementation evidence must come from the owning hosts.
- No release or package publication is implied or authorized.

Related: [ProtocolAi issue #13](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/issues/13), [Event Envelope v1](EVENT_ENVELOPES.md).


## Consumer conformance checkpoint — CiAi executes fixture manifest 1.6.0 (2026-12-26)

CiAi now has a real consumer-side execution of the ProtocolAi portable fixture pack. Its development source commit [f972c940dd13168c9b727467992ae3ee71e3ee2e](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/commit/f972c940dd13168c9b727467992ae3ee71e3ee2e) pins ProtocolAi to this repository's exact development commit `ba3eeda371f43b272d470181ed7268dde749b34c`. The integration harness reads `manifest.json` and fixture JSON directly from `external/ProtocolAi`, then executes each declared expectation through the actual ProtocolAi envelope and typed-payload readers.

- [CiAi Contract Verification #1938](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/actions/runs/52034357640), job **Cog ecosystem and portable ProtocolAi contract**: **success**.
- All 20 manifest-declared scenarios executed against the exact pinned ProtocolAi source.
- The `envelope.downstream-notification.revision-mismatch` case proves the intended two-stage boundary: the envelope is structurally accepted, while the typed `ProtocolDownstreamNotification` reader rejects the conflicting payload causal revision.
- CiAi's source-pin and fixture-consumer evidence is therefore established for this exact commit and job.

**Qualification:** the other `contract` job in CiAi Contract Verification #1938 failed, so this result must not be described as a fully green CiAi contract/package workflow. CiAi subsequently advanced to [`ca981fcba7f69bdacdd83efc64ae9e9e699a524e`](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/commit/ca981fcba7f69bdacdd83efc64ae9e9e699a524e), one commit later, with only documentation and test-revision literals changed. Its exact-head Contract Verification #1939, Cog Ecosystem Integration #1249, and Pages #733 were queued/pending when this checkpoint was recorded; Sith Policy #1998 had passed. Do not transfer the earlier fixture-job result to the later SHA without checking its own run.

This checkpoint closes the specific CiAi portable ProtocolAi fixture-consumer proof for commit `f972c940...`; it does not close the separate GrammarAi observer schema / host-selected snapshot test, CommandAi enriched-precondition and command-outcome identity alignment, or any host-owned producer authentication, durable inbox/outbox, deduplication, replay, causal-gap buffering, authorization, or execution. GrammarAi issue #14 still records the real observer/host consumer test as outstanding. CommandAi issue #1 still has unresolved proposal/command outcome identity semantics. Those remain with their owning repositories and host.

The earlier December 18 producer-side mapper notes above are historical; this December 26 checkpoint supersedes the claim that CiAi has not consumed fixture revision 1.6.0. No package publication is involved; NuGet remains frozen.

## Exact-head CiAi consumer and contract verification — 2026-12-27

The earlier checkpoint above recorded the first consumer run on CiAi commit `f972c940...`. The subsequent exact-head verification is now complete on CiAi development commit [`ca981fcba7f69bdacdd83efc64ae9e9e699a524e`](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/commit/ca981fcba7f69bdacdd83efc64ae9e9e699a524e), which pins ProtocolAi source at `ba3eeda371f43b272d470181ed7268dde749b34c`.

- [CiAi Contract Verification #1939](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/actions/runs/52034558097): **overall success**. Its **Cog ecosystem and portable ProtocolAi contract** job executed all 20 fixture manifest expectations through the actual ProtocolAi envelope and typed-payload readers. Its separate **contract** job also passed restore, build, contract tests, package validation, and the isolated external package-consumer build. The workflow packed artifacts for inspection; no NuGet publication is claimed.
- [CiAi Cog Ecosystem Integration #1249](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/actions/runs/52034558044): the **vertical-contract** job passed, including exact ProtocolAi and GrammarAi source-pin verification and the vertical contract proof. The separate **verify-live-provider-evidence** job failed at `Verify retrieved provider evidence`. Therefore this workflow is not green and live-provider evidence verification remains open.
- [CiAi Exact Commit Evidence #516](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/actions/runs/52034558151): failed at `Observe and validate exact source evidence`, after resolving the source run, downloading its provenance archive, and building the pinned observer. This remains an exact-evidence observer failure; it does not invalidate the separately passing fixture consumer or contract suite.
- ProtocolAi exact-head checks on [`28196b77d5245db6237479498c687e28ab3c1491`](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/28196b77d5245db6237479498c687e28ab3c1491) are all green: [Build/test/package #965](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/52034702765), [Sith Policy #630](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/52034702758), and [FSM_API adoption #34](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/52034702771).

This establishes CiAi's portable fixture consumer and contract/package validation on the exact `ca981fc` source revision. It does not establish successful live-provider evidence verification, exact-source evidence observation, GrammarAi's host-selected observer-schema proof, CommandAi's proposal/command outcome identity decision, or host-owned authentication, durable delivery/replay, authorization, and execution. Those boundaries remain open and owned by their respective repositories. NuGet remains frozen; ProtocolAi `master` is untouched.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
