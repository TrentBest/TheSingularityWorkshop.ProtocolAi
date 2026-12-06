<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" />
  </a>
</p>

# ProtocolAi — ecosystem adoption map

**Status:** implementation guidance, not a release or dependency mandate.  
**Authority:** ProtocolAi owns reusable protocol identity and versioned exchange contracts. Each consuming repository owns its domain semantics and decisions.

## 1. The rule

Use ProtocolAi when a repository must name, encode, validate, or exchange a stable meaning across a repository/process/host boundary.

ProtocolAi may provide:
- application-defined vocabularies and stable integer symbol identities through `ProtocolBuilder` / `ProtocolDefinition`;
- versioned event envelopes and typed payload contracts;
- correlation, causation, idempotency, producer identity, timestamps, provenance, and causal revision fields;
- deterministic serialization/deserialization and validation;
- portable conformance fixtures.

ProtocolAi does **not** provide:
- transport (HTTP, WebSocket, TCP, UDP, queues, GitHub dispatch);
- durable inbox/outbox, storage, delivery, retries, ordering, deduplication, replay, or exactly-once guarantees;
- authentication, authorization, trust decisions, human approval, policy, or capability grants;
- workflow orchestration, command execution, provider invocation, scheduling, or UI;
- domain-owned truth, evidence verification, or semantic acceptance.

An envelope's presence is not proof that its producer is trusted, its claim is true, or its requested effect is authorized.

## 2. Priority integration: CiAi Autonomous Development / CODE RED

The first ecosystem priority is the working CiAi self-development vertical slice tracked by [CiAi #56](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/56), not broad ProtocolAi adoption or generalized cross-repository architecture. CiAi must first observe its own exact CI run, produce and deliver its canonical evidence report, hand accepted evidence to the CODE RED controller, receive a bounded proposal, and preserve the host authorization boundary through a repeatable safe improvement cycle.

ProtocolAi's contribution is deliberately narrow and should be driven by concrete gaps reported by CiAi, HeadlessAi, or FSM_Execution:
- provide stable, domain-neutral vocabulary identities and the versioned event-envelope/payload contracts needed at the actual handoff;
- maintain portable fixtures and exact-revision conformance tests for the fields and failure cases the live pipeline consumes;
- preserve candidate/run/attempt/provenance and message/correlation/idempotency distinctions without interpreting CI evidence or declaring a gate successful.

The broader semantic-stack composition tracked by [CiAi #58](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/58) is subordinate to #56. Support its CiAi-owned vocabulary/GrammarAi/CommandAi composition where it unblocks the same vertical slice, but do not let it displace exact-run observation, canonical report delivery, provider invocation, same-task proposal correlation, or the safe red/repair/revalidation proof. Do not add abstractions or consumer dependencies without a demonstrated API gap and exact-revision test.

ProtocolAi does not own the CODE RED report's CI-specific meaning, evidence verification, verdict, transport/delivery, durable replay, host authentication, authorization, or execution. Those remain CiAi and host responsibilities. Existing source-level interoperability is useful progress, not proof that the complete autonomous-development loop is operational.

## 3. Adoption levels

1. **Direct contract consumer/producer:** references the released ProtocolAi contract package (only when the required API is actually released and version-pinned).
2. **Fixture-only conformance:** consumes the portable JSON fixtures in tests without adding a runtime dependency. This is the preferred first step for independent repositories.
3. **Vocabulary mapping:** defines its own domain vocabulary with ProtocolBuilder when stable cross-boundary names/IDs are useful.
4. **No adoption:** keep the repository independent when it owns local domain logic and has no current exchange boundary.

Do not add a ProtocolAi package reference merely to use integer IDs internally. Do not make ProtocolAi a transitive prerequisite for unrelated MicroBundles.

## 3. Repository-by-repository instructions

### AI language and execution

| Repository | Required use | Explicitly do not |
|---|---|---|
| **GrammarAi** | Treat each `ProtocolDefinition` as the vocabulary/category identity (`ProtocolId`) and each `ProtocolSymbol` as a member local to that definition (`SymbolId`); external references are the qualified `(ProtocolId, SymbolId)` pair. GrammarAi owns node kinds, contextual roles/slots, productions, cardinality, ordering, composition, and structural validation. Its host-supplied `IGrammarExternalReferenceResolver` must resolve against the exact request catalog/capability snapshot and distinguish `ResolvedAndExposed`, `UnknownProtocol`, `UnknownSymbol`, and `NotExposed`. Keep GrammarAi structure-definition ID/version and proposal-codec wire version separate from ProtocolAi vocabulary identity/version; the host binds the request to the selected catalog snapshot and negotiated codec version. Use ProtocolAi EventEnvelope v1 only for actual event exchange, not as a replacement for GrammarAi's structural proposal codec. | Do not duplicate global vocabulary metadata or mint competing category/member IDs; do not let GrammarAi own host exposure/authorization, evidence truth, event semantics, or execution. |
| **CommandAi** | Use ProtocolAi vocabulary identities for stable command/event names where they cross a host boundary. Map command proposal and outcome to typed event kinds/payloads; include correlation and idempotency identity. CommandAi remains owner of command meaning, proposal validation, outcome semantics, and effect-specific idempotency rules. | Do not dispatch, authorize, execute, or claim durable idempotency based only on an envelope. Do not force Profiles or FSM_REST. |
| **HeadlessAi** | Keep provider request/response adapters provider-specific. At the host integration edge, optionally wrap a completed invocation, failure, or cancellation as a ProtocolAi event with correlation and provenance. Preserve raw provider response separately from validated application meaning. | Do not make ProtocolAi a required dependency for simple HTTP calls; do not treat model output or a valid envelope as trusted instructions. |
| **CiAi** | **Highest-priority integration: support CiAi #56 CODE RED first.** Provide only the stable identities, typed event/payload contracts, and portable fixtures required for exact-run self-observation, canonical report/evidence handoff, correlation, and downstream gate reevaluation. Coordinate the #58 semantic-stack vocabulary work where it directly unblocks that same vertical slice. CiAi owns CI vocabulary meaning, candidate identity, evidence collection/verification, diagnostic normalization, verdict, and autonomous-development policy. Require exact repository, full candidate checkout SHA, workflow/run/attempt/job identity, and evidence digest/provenance. | Do not let ProtocolAi decide whether a build passed, authenticate evidence, deliver or durably replay reports, authorize repair, or execute CI. Do not allow broad semantic-stack work to displace the #56 self-development proof. |
| **CiAi.CogA** | No runtime ProtocolAi dependency needed for the catalog's local capability records. If catalog changes are emitted, publish typed capability-declared/changed events with provider and pinned revision provenance. | Registration is not authorization or proof of provider behavior. |
| **CiAi.CogB** | Map bounded request creation/acceptance and request lifecycle notifications to typed events. Preserve request ID, idempotency key, pinned provider/source revision, contract version, and expiry. | Do not move request-book validation or durable idempotency into ProtocolAi. |
| **CiAi.CogC** | Consume result events and correlate them to the exact request, provider repository, pinned source SHA, and contract version. Preserve Published/Failed/Partial/Cancelled/Unknown distinctly. | A matching envelope or digest does not prove output correctness or publication truth. |
| **CiAi.CogD** | Keep default-deny policy and exact-match authorization entirely local. A policy decision may be reported as a typed event, carrying policy revision/provenance. | Never interpret protocol identity as a permission or let ProtocolAi own policy. |
| **CiAi.CogE** | Consume lifecycle observations as typed events and project evidence for humans/downstream systems. Preserve contradictory, missing, and out-of-order observations; use correlation/causation and producer provenance. | Do not infer missing success, reclaim, acceptance, or delivery from an envelope. |

### Runtime, hosts, and Experience composition

| Repository | Required use | Explicitly do not |
|---|---|---|
| **FSM_COS** | Keep composition contracts and MicroBundle resolution independent. If runtime assembly/lifecycle is emitted to a remote observer, use ProtocolAi envelope and vocabulary at the host adapter boundary. The host supplies producer identity and provenance. | Do not add ProtocolAi as a mandatory dependency of the composition engine or put transport, authorization, or event persistence inside COS. |
| **FSM_Execution** | Use typed events for execution lifecycle observations (accepted, started, yielded, completed, failed, cancelled) and command outcomes. Carry correlation to the originating request and causal sequence/revision where required. FSM_Execution owns execution, state transitions, retry policy, cancellation, and effect idempotency. | Do not treat an event contract as an execution plan, authority token, durable queue, or scheduler. |
| **Experiences** | Define stable Experience/manifest/session/bridge event vocabulary using ProtocolBuilder where names cross WebApp/AnyApp/MyVR/ServerApp. Use versioned envelopes for hello/welcome, experience request/state, heartbeat, event, error, and synchronization observations. Keep immutable Experience/artifact identity and protocol version explicit. | Do not make browser input authoritative; no remote shell, arbitrary command execution, or executable code loading. |
| **ServerApp** | Own server-side protocol endpoints and durable messaging. Use ProtocolAi for typed event contracts between server roles and clients; authenticate producer/session before accepting, authorize each effect, and persist inbox/outbox plus dedup/replay outside ProtocolAi. | Do not make ProtocolAi the server, transport, database, identity provider, or policy engine. |
| **WebApp** | Use the Experiences/ServerApp contract at its host boundary. Validate envelope shape/version and session/correlation/sequence at the adapter; send only allowlisted intents. Prefer fixture-only conformance until the envelope API is released. | Do not trust client-side validation or give the browser authority from a protocol symbol. |
| **AnyApp** | Use the same Experience bridge vocabulary as WebApp and MyVR. Validate and correlate incoming requests, resolve immutable artifact identity, then hand off to host authorization and FSM_COS/Foundry. | Do not load or execute browser-supplied payloads; no protocol contract may bypass local trust checks. |
| **MyVR** | Produce/consume Experience session, observer, interaction, synchronization, and heartbeat events through the shared bridge contract. Keep headset input and presentation semantics local; map only stable cross-manifestation events. | Do not add a separate VR-specific protocol vocabulary where the shared Experience contract suffices. |
| **StoryBuilder** | Use ProtocolAi only for export/import or campaign collaboration events that cross a host boundary: timeline/character/place/event identity, revision, and provenance. Keep story schema and fictional continuity domain-owned. Separate implementation facts from fictional assertions in provenance/source metadata. | Do not force a runtime dependency for local authoring; do not treat narrative statements as verified facts. |

### Infrastructure and domain repositories

| Repository | Required use | Explicitly do not |
|---|---|---|
| **MicroBundleDomain** | Keep its manifest/capability contracts transport-neutral. If a MicroBundle declares externally exchanged event names, use an optional ProtocolDefinition reference or documented vocabulary mapping; GrammarAi remains optional too. | Do not add ProtocolAi as a base MicroBundle dependency or move bundle identity/version/dependency semantics into it. |
| **MicroBundleRepository** | Keep artifact identity (bundle ID, version, SHA-256), storage, retrieval, and integrity checks local. If remote repository operations emit events, wrap operation observations in ProtocolAi envelopes at the adapter boundary. | Do not let ProtocolAi own artifact identity, blob paths, persistence, or transport. |
| **MicroBundleIngestor** | Use stable ProtocolAi vocabulary for ingest lifecycle events only if they are consumed outside the process; include artifact hash and source provenance. | Do not use ProtocolAi to parse, inspect, approve, or store artifacts. |
| **FSM_REST** | Remain the HTTP capability/transport substrate. An adapter may map HTTP request/response observations to ProtocolAi event contracts; ProtocolAi is not a REST schema or transport dependency. | Do not merge REST operation descriptors with event envelope semantics. |
| **DataWarehouse** | Store protocol envelopes as opaque/versioned event records when persistence is needed; index correlation, producer, timestamp, and provenance without rewriting the original bytes. Own retention, query, access control, and replay policy. | Do not make the warehouse's internal data model depend on every domain vocabulary or treat storage as validation/authorization. |
| **Ontology** | Remain independent. A consumer may map a ProtocolAi symbol ID into an OntologyIndex, but Ontology owns ontology addresses and relationships. | Do not add a ProtocolAi package dependency; current integer-only boundary is correct. |
| **Profiles** | No direct dependency. A host may use protocol identities to refer to profile-related events, but Profiles owns entity identity, claims, disclosure, and observer-specific representations. | Do not leak private profile data into payloads without host disclosure policy. |
| **Economy** | No direct dependency for internal ledger/domain operations. If cross-service transactions or market events are later exchanged, define Economy-owned payloads and use envelopes for correlation/idempotency/provenance. | Do not make ProtocolAi the ledger, currency model, or transaction authority. |
| **Physics / Gestures / Learning** | No direct dependency for simulation, posture, gesture, or learning-domain models. At a remote session boundary, a host may map selected user intents or simulation observations to shared Experience events. | Do not use protocol vocabularies as a substitute for domain models or high-frequency simulation data paths. |
| **Renderer / Visualize / GUI** | No direct dependency for rendering, scene graphs, frames, or pixels. A host may exchange low-frequency scene/session control events through Experiences. | Do not route per-frame render data through event envelopes. |
| **Benchmarks and test-only repositories** | Use fixture JSON or contract test helpers only when explicitly validating a consumer boundary. | No production dependency. |

## 4. Event contract rules for every adopter

- Validate schema name and version before typed payload interpretation.
- Reject malformed required fields, duplicate JSON properties, invalid provenance, unsupported schema versions, and mismatched event-kind/payload pairs.
- Keep source producer identity distinct from authenticated principal identity. The host authenticates the producer.
- Correlation links related messages; causation identifies the immediate predecessor; idempotency keys identify a requested effect. They are not interchangeable.
- Use full immutable candidate/artifact revisions and content digests where provenance requires them.
- Event timestamps are claims from the producer; host receipt time is separate.
- Preserve unknown/partial/failed/cancelled states. Never upgrade them to success.
- Do not assume delivery, order, durability, exactly-once processing, or replay protection from the envelope.
- Keep domain payloads small and bounded. Large artifacts travel through artifact/repository channels and are referenced by immutable identity/digest.
- Share fixtures and tests before adding a runtime package dependency.

## 5. Adoption order

1. **First conformance wave — CODE RED critical path:** CiAi #56 with HeadlessAi and FSM_Execution; prioritize only the ProtocolAi contract/fixture gaps that unblock exact-run report acceptance and same-task proposal correlation. CiAi #58's semantic-stack composition is supporting work, not a substitute for the self-development proof. Then continue CiAi + Cogs and CommandAi conformance. These have concrete request/result/lifecycle boundaries.
2. **Second wave:** Experiences, ServerApp, WebApp, AnyApp, MyVR. Agree one shared Experience bridge vocabulary and verify each host adapter.
3. **Third wave:** MicroBundleRepository, MicroBundleIngestor, StoryBuilder, FSM_REST, DataWarehouse. Add only specific event observations that have a real external consumer.
4. **Remain independent:** Ontology, Profiles, Economy, Physics, Gestures, Learning, Renderer, Visualize, GUI, FSM_COS core, MicroBundleDomain core.

## 6. Release and verification boundary

The current portable EventEnvelope v1 fixture set is an initial baseline, not exhaustive conformance. Each adopter should:
1. pin the fixture revision it consumes;
2. test valid source/command envelopes and negative schema/kind/payload cases;
3. add relevant provenance, duplicate-property, causal-metadata, size, and unknown-extension cases;
4. record repository commit SHA and test-run evidence;
5. avoid referencing an unreleased API or adding a package dependency until the required contract is present in a released package version.

No NuGet publication, merge, deployment, or release is implied by this guide.


## 7. Supplemental repository audit — 2026-11-14

This supplement records additional active Workshop repositories found in the current installed-repository inventory and checked against their `development` source. It extends the earlier 27-repository map; it does not convert every repository into a ProtocolAi consumer. The original classifications and dependency guardrails above remain authoritative.

### New candidates and handoffs

| Repository | Assessment | ProtocolAi-shaped boundary | Handoff |
|---|---|---|---|
| **SingularityBot** | **Candidate — cross-boundary only** | Bot command lifecycle and match/session observations exchanged with ServerSC2/ServerApp. ProtocolAi can identify event kinds and carry correlation, causation, idempotency, and provenance. | [SingularityBot #15](https://github.com/TrentBest/TheSingularityWorkshop.SingularityBot/issues/15) |
| **ServerSC2** | **Deferred candidate — evidence contract exists; cross-repository event consumption is not wired** | ServerSC2 has a versioned `Sc2MatchEvidence` contract and validator, while ServerApp currently consumes only the game-neutral `IGameSessionAdapter` / `GameSessionSnapshot` lifecycle. The inspected SC2 adapter maps `Sc2RuntimeSessionSnapshot` to that lifecycle; it does not consume `Sc2MatchEvidence` or a ProtocolAi envelope. Reassess when a real producer/consumer mapping is implemented and exact-revision fixture tests prove it. ServerSC2 remains authoritative for SC2 evidence; ServerApp owns host lifecycle and authority. | [ServerSC2 #1 discussion](https://github.com/TrentBest/TheSingularityWorkshop.ServerSC2/issues/1#issuecomment-6875447415) |
| **CreatorNetwork** | **Candidate — publication federation** | Publication finalized/revised/published/unpublished/revoked/exported/imported events exchanged between independent nodes, providers, discovery services, and clients. | [CreatorNetwork #7 discussion](https://github.com/TrentBest/TheSingularityWorkshop.CreatorNetwork/issues/7#issuecomment-6875446884) |
| **The / Architect** | **Migration candidate — local duplicate exists** | Replace the local ProtocolAi-like identity tables only after exact compatibility is proven; shared ProtocolAi owns reusable qualified vocabulary identity, while Architect owns action/surface meaning and host policy. | [The #19](https://github.com/TrentBest/The/issues/19#issuecomment-6875495879) |
| **Hermit** | **Deferred candidate — future cross-host lifecycle** | Task, capability, approval, execution, and evidence observations only when they cross a process/host boundary or need durable external observers. Keep the in-process runtime independent for now. | [Hermit #5](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/issues/5) |
| **ServerApp** | **Existing candidate — shared host contract** | Game-neutral server-role, session, and downstream lifecycle events. Coordinate one shared event vocabulary with ServerSC2 rather than duplicating SC2-specific result semantics. | [ServerApp #11](https://github.com/TrentBest/TheSingularityWorkshop.ServerApp/issues/11#issuecomment-6839798702) |

### Exact ownership guardrails for these candidates

**SingularityBot and ServerSC2 are not a request to replace the SC2 protocol.** Blizzard's protobuf/WebSocket API remains the game transport and command schema. Game-version-specific unit, ability, order, and raw action IDs remain owned by the SC2 adapter/game-data mapping. SingularityBot's `BotCommandVocabulary` remains the bot-owned proposal vocabulary; `BehaviorCommand`, strategy arbitration, validation, observation reconciliation, and action dispatch remain in SingularityBot. Do not send per-frame observations or actions through ProtocolAi. Use ProtocolAi only for semantic identities and low-frequency events that genuinely cross a host/process boundary. For the complementary structural boundary and why GrammarAi is not a SingularityBot runtime dependency, see [GrammarAi's SingularityBot integration guide](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/INTEGRATION_SINGULARITYBOT.md).

**ServerSC2 remains authoritative for match evidence.** A ProtocolAi envelope can correlate a match result and replay-evidence payload; it cannot prove that the producer is authentic, that the replay is valid, or that the result is correct. Preserve exact session/participant/build identities, SC2 game/map version, terminal player results, replay artifact digest, and validation outcome in the ServerSC2-owned payload. Unknown, incomplete, contradictory, or replay-mismatched evidence remains non-success.

**CreatorNetwork retains publication and rights semantics.** ProtocolAi may correlate publication lifecycle events across providers. It does not authenticate a creator, establish copyright ownership, prove licensing, grant access, enforce audience disclosure, or authorize publication. Hashes and envelope validity are not rights or trust proofs. Credentials and private profile projections do not belong in portable event payloads.

**Hermit retains orchestration and authority.** ProtocolAi may make task lifecycle observations interoperable; it does not become the task state machine, capability registry, approval engine, execution runtime, durable memory, or audit store. A fixture-only test is the correct first step until a real remote consumer exists.

### Additional screened repositories

| Repository / group | Result | Reason |
|---|---|---|
| **FSM_NeuralNetworks** | **No direct adoption now** | Neural graph, node, port, and tensor identities are local model semantics. If execution traces later cross a service boundary, wrap a bounded domain-owned trace/event in ProtocolAi at the adapter edge; do not make the neural core depend on it. |
| **Benchmarks.GUI / Benchmarks.DataWarehouse and other benchmark projects** | **Fixture-only when testing a consumer contract** | Benchmark identity and measurement evidence belong to the benchmark domain. No runtime ProtocolAi dependency. |
| **TheForge (legacy Unity-era repository)** | **No current candidate established** | Its inspected README describes a Unity editor/meta-framework and package registry/arbitration concepts, but no current interoperable ProtocolAi boundary was established in this pass. Revisit only if an active external protocol consumer is identified. |
| **The / Architect legacy AI files** | **Migration candidate; see issue #19** | Local ProtocolAi/GrammarAi/CommandAi copies already exist. Converge on shared packages only after exact API and legacy-ID compatibility tests; keep Architect authorization and execution host-owned. |
| **raWWar** | **Indirect only** | It is an active Experience, but no independent event protocol is established by the inspected README. Reuse the shared Experiences/ServerApp session boundary if multiplayer/remote hosting requires one; do not add per-frame game traffic to ProtocolAi. |
| **FSM_Bot / B4G-Bot / B4G_Bot / B4GBot** | **Legacy/example or placeholder; no new adoption** | FSM_Bot is a blank ExampleBot using Blizzard's SC2 client protocol; the B4G repositories are placeholder shells. The current SingularityBot/ServerSC2 handoff is the relevant active boundary. |
| **SingularityWarehouse** | **Defer** | The README describes a broad cross-application data fabric, but this pass did not establish an active typed event/message contract. Revisit when a concrete producer/consumer boundary exists; do not confuse it with DataWarehouse. |
| **Gauntlet** | **No direct adoption for the current evidence handoff** | Gauntlet's sealed run report is a provenance-bound evidence artifact consumed by CiAi; that artifact handoff does not itself establish a shared event stream. Gauntlet owns campaign execution/findings/report sealing; CiAi owns evidence verification/correlation and the gate verdict. Reassess only if multiple independent hosts consume actual run-lifecycle events; begin with fixture-only conformance. See [Gauntlet #1 assessment](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/issues/1#issuecomment-6889773830). |
| **raWWar** | **No direct adoption for the current pipeline lane** | raWWar's CiAi-shaped TRX and workflow-provenance artifacts are evidence outputs, not a demonstrated ProtocolAi event boundary. raWWar owns game/test domain semantics; CiAi owns evidence interpretation and gate verdicts. Do not add ProtocolAi merely to wrap artifacts. Reassess only if a real cross-host event consumer emerges. |
| **Workshop** | **No direct adoption** | The zeroth MicroBundle exposes a stable BundleId and delegates artifact resolution/composition to MicroBundleRepository/FSM_COS. No event exchange boundary is present. |
| **FSM_Helix** | **No adoption** | The repository explicitly preserves an older Helix/WPF rendering experiment, not a current supported runtime boundary. |
| **FSM_API_Unity, FSM_ProjectTemplates, FSM_API_Benchmark, DoctorFSM, DiceFSM, FSM_Bot_Editor, FSM_Dungeon, FSM_PackageManager** | **No direct adoption** | These are FSM_API integration/examples/templates/benchmarks or placeholder repositories; no stable cross-repository event contract was identified. |
| **MyCity** | **Insufficient source evidence** | The inspected README is a minimal shell; no current message or protocol boundary was established. |
| **Agents.LLM** | **Insufficient active domain evidence** | The inspected development README is only a minimal shell; no concrete message or cross-process contract was established. Do not infer adoption from the repository name. |
| **SingularityWorkshopAcademy, SingularityShipBuilder, SingularitySoldiers, SingularityBunnies, ShowcasePong** | **No source-based assessment possible** | The repository contents endpoint reports these repositories as empty. Reassess if source is added. |
| **SingularityWarehouse** | **Defer / separate legacy review** | It describes a broader data-fabric concept, but this pass did not establish an active consumer contract that justifies ProtocolAi integration. Do not conflate it with the separate low-level DataWarehouse library. |

### Broader account-repository screening

The installed-repository inventory also contains older samples, personal projects, business/BIM utilities, static documentation repositories, and empty scaffolds. The following were screened at repository-metadata/README level during this pass. None currently justifies a ProtocolAi issue or runtime dependency; this is a negative screen, not a claim that every historical source file in each repository was deeply audited.

| Repository group | Screened repositories | Result |
|---|---|---|
| **FSM/API examples and legacy integrations** | `FSM_API.ConsoleApp`, `FSM_API_Unity`, `FSM_UnityIntegration`, `FSM_UnityIntegrationAdvanced`, `FSM_UnityCompatability`, `FSM_LayerTemplate`, `FSM_Layer_Serialization`, `FSM_Layer_Generics`, `FSM_Layer_DependencyInjection`, `FSM_ProjectTemplates`, `FSM_PackageManager`, `DoctorFSM`, `DiceFSM`, `FSM_Bot_Editor`, `FSM_Dungeon`, `FSM_API_Benchmark` | Examples, adapters, templates, benchmarks, or legacy scaffolds. No independent message/event contract was identified. |
| **BIM / Revit / business tools** | `TrentCoRetailManager`, `DynamoNodes`, `AmazonBIM`, `DSD_BIM`, `FTI_BIM`, `ZeroTouchFTI`, `RevitFamilyManagerBuilders` | The inspected material describes local Revit document operations, UI/builders, or tutorial work. Stable local domain types are sufficient unless a real cross-application event/API contract is introduced. |
| **Static, learning, ranking, and utility repositories** | `Tutorials`, `Rankings`, `RankingLists`, `Diagrams`, `GitHackforFun`, `SimpleDemos`, `TrentBest.github.io`, `AnyApp-2026-06-28_19-34-37` | Static content, archived snapshot, or standalone utilities; no runtime protocol boundary. |
| **Older bot/game experiments** | `FSM_Bot`, `B4G-Bot`, `B4G_Bot`, `B4GBot`, `MineField`, `MyCity` | ExampleBot is a blank SC2 client-protocol sample; the B4G/MyCity/MineField material inspected here does not establish a current interoperable consumer. The active bot/session path is SingularityBot + ServerSC2 + ServerApp. |
| **Empty repository scaffolds** | `ConstructorBots`, `SingularityWorkshopAcademy`, `SingularityShipBuilder`, `SingularitySoldiers`, `SingularityBunnies`, `ShowcasePong` | GitHub reports no repository contents. No source-based adoption decision is possible until code is added. |
| **Unrelated or historical projects** | `FaithTechInc`, `FSM_Helix`, `TheForge`, `SingularityWarehouse` | FaithTechInc returned no README content; FSM_Helix explicitly preserves an old rendering experiment; TheForge is a Unity-era editor/meta-framework; SingularityWarehouse is a separate data-fabric exploration with no current typed event contract established. Reassess only if an active cross-system protocol boundary appears. |

This screening does not imply that ProtocolAi should become a common dependency across all Workshop repositories. The default remains **no dependency** until a concrete producer/consumer boundary demonstrates a need for stable shared identity or interoperable event contracts.

### Recommended next sequence

1. **ServerSC2 ↔ ServerApp:** defer ProtocolAi adoption until the existing `Sc2MatchEvidence` contract is actually connected to an independently consumed ServerApp/downstream event boundary. Today ServerApp consumes only `GameSessionSnapshot`; the SC2 evidence validator is not wired into production runtime. First prove the evidence producer and mapping, then fixture-only envelope conformance; keep ServerSC2 authoritative for SC2 result/replay evidence and ServerApp authoritative for host lifecycle and effects.
2. **SingularityBot:** decide whether the bot-to-host boundary needs a shared event vocabulary. Preserve the current bot command vocabulary and the SC2 adapter; do not create a global catalog of every game ability.
3. **CreatorNetwork:** identify one publication lifecycle event that is actually exchanged between independent providers/consumers; start with fixture-only conformance.
4. **Hermit:** defer runtime adoption until its first real multi-host consumer exists; use fixtures for a task/approval event in the deterministic fake-environment test.
5. Promote any candidate from fixture-only to direct package consumption only after the owning repositories identify a real boundary, pass exact-revision consumer tests, and the required ProtocolAi API exists in an explicitly released package.

The handoffs above are assessment issues/comments, not implementation mandates. No consuming repository received a ProtocolAi package dependency in this pass.

## 8. Repository notification log — 2026-11-14

The adoption map above is the living design reference. The following repository-owned issues have been given direct links to this document so their maintainers/LLMs can revisit the assessment when the relevant work enters their development cycle. These are coordination handoffs, not requests to interrupt current work or add immediate dependencies.

| Repository | Repository discussion |
|---|---|
| CiAi | [#58 — semantic stack composition](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/58#issuecomment-6885042967) |
| CommandAi | [#1 — durable command observers and evidence-bound reactions](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi/issues/1#issuecomment-6885039972) |
| Experiences | [#22 — multiplayer networking showcase](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/22#issuecomment-6885041874) |
| FSM_Execution | [#8 — governed CI-to-agent orchestration](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/8#issuecomment-6885040762) |
| Hermit | [#5 — cross-host task lifecycle assessment](https://github.com/TrentBest/TheSingularityWorkshop.Hermit/issues/5#issuecomment-6885039060) |
| SingularityBot | [#15 — cross-boundary bot command and match lifecycle](https://github.com/TrentBest/TheSingularityWorkshop.SingularityBot/issues/15#issuecomment-6885037439) |
| AnyApp | [#8 — AnyApp ↔ WebApp local bridge and desktop deep-link contract](https://github.com/TrentBest/AnyApp/issues/8#issuecomment-6885194891) |
| StoryBuilder | [#8 — real timeline model and cross-host event boundary assessment](https://github.com/TrentBest/StoryBuilder/issues/8#issuecomment-6886866255) |
| MicroBundleIngestor | [#5 — ingestion request/result envelope assessment](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleIngestor/issues/5#issuecomment-6886866916) |
| FSM_REST | [#18 — optional Extensions adapter boundary assessment](https://github.com/TrentBest/TheSingularityWorkshop.FSM_REST/issues/18#issuecomment-6886867594) |
| Gauntlet | [#1 — current evidence-artifact handoff does not require ProtocolAi](https://github.com/TrentBest/TheSingularityWorkshop.Gauntlet/issues/1#issuecomment-6889773830) |

Other repository discussions already contain this guide's link and repository-specific boundaries, including ServerSC2, ServerApp, HeadlessAi, WebApp, MyVR, CreatorNetwork, MicroBundleRepository, DataWarehouse, FSM_REST, and FSM_COS. Their existing issues remain the place to update adoption notes; do not create duplicate tracking issues.

When a repository is notified, its LLM should:
1. Read the relevant repository row and global event-contract rules in this guide.
2. Compare them with the current `development` source and identify a real producer/consumer boundary.
3. Record one of: adopt fixture-only conformance, defer until a boundary exists, or no adoption.
4. If appropriate, update its own adoption note/issue during its normal development cycle, preserving domain ownership and exact source revisions.
5. Add a runtime dependency only after the required ProtocolAi API is explicitly released and exact-revision consumer tests justify it.

Notification does not authorize source changes, dependency additions, package publication, merges, deployment, or release.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
