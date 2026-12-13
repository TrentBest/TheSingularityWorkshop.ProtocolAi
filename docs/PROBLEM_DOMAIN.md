<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# ProtocolAi problem domain

## The human problem

Software that exchanges structured information with an LLM often relies on words that can be misspelled, paraphrased, or interpreted inconsistently. A host needs a stable way to say which concept is meant without pretending the model itself is a source of authority.

ProtocolAi provides two complementary application-owned contracts. Its vocabulary layer defines stable numeric symbol identities, human-facing names, and associated values. Its event layer defines typed, versioned message envelopes for interoperable observer, evidence, gate, notification, and command-outcome exchanges. Neither layer is an inference engine or an authority system.

## Domain model

- **Protocol definition** — an immutable, named vocabulary with a non-zero protocol identity.
- **Symbol** — a uniquely identified named entry with an application-owned value.
- **Reference** — a protocol-qualified symbol identity, so an integer is not mistaken for a globally unique name.
- **Value** — either a reference to a known symbol or an explicit literal.
- **Payload** — a protocol-qualified collection of values that can be validated and resolved against a definition.
- **Builder** — the authoring surface used to construct a definition before it is consumed.
- **Event envelope** — a versioned message boundary with schema identity, message/correlation/causation/idempotency fields, producer claim, event kind, occurrence time, and JSON payload.
- **Typed event payload** — one of the closed v1 observer-registration, source-event, observer-evaluation, gate-transition, downstream-notification, or command-outcome contracts.
- **Candidate provenance** — distinct claims for repository/candidate, event and tested-checkout SHAs, workflow-definition identity, run/attempt/job, evidence reference, and evidence digest.
- **Typed envelope reader/factory** — binds supported payload types to event kinds and verifies kind/payload and causal-metadata consistency.

## Responsibilities

ProtocolAi owns two bounded contract surfaces. The vocabulary API describes definitions deterministically, encodes known values as references, preserves unknown values as literals, and validates that payloads belong to the expected protocol and refer only to defined symbols. The event API serializes and validates a versioned envelope, provides typed payload contracts, and preserves correlation, causation, idempotency, candidate-provenance, and causal-revision fields. Typed factories/readers enforce supported event-kind/payload pairings and metadata consistency.

ProtocolAi does not own model inference, prompts as an execution mechanism, endpoint transport, durable message delivery, inbox/outbox persistence, retry, deduplication, replay, evidence retrieval/verification, CI verdicts, command syntax/codecs, authorization, application state, or side effects. Envelope metadata and provenance are producer claims until independently authenticated and checked by the host. A known symbol is a vocabulary fact, not a permission grant; a valid envelope is not proof of truth or permission.

## Boundary with the other AI packages

- **GrammarAi** can reference protocol symbols when describing legal structure; it owns grammar rules, not vocabulary meaning.
- **CommandAi** can carry action/parameter identities in a proposal; it must not silently invent what those identities mean.
- **HeadlessAi** can exchange request/response content with a configured endpoint; transport does not establish semantic correctness.
- **CiAi** owns CI-specific vocabulary meaning, exact-run observation, evidence retrieval/verification, and CI verdicts; ProtocolAi only supplies the generic envelope/payload shape.
- **The host** selects trusted definitions, versions, policies, and allowed operations, and owns authenticated delivery, durable replay, causal ordering, authorization, and execution.

These are responsibility boundaries, not a claim that every end-to-end adapter currently exists. Verify integration against the current source and tests before treating two packages as interoperable.

## Resource boundaries

Protocol definitions accept at most 4,096 symbols; payloads accept at most 65,536 values and 1,048,576 literal characters in aggregate. JSON payload input is capped at 8,388,608 UTF-16 characters and its array count is checked before wire records are materialized. Protocol and symbol names are limited to 256 UTF-16 characters, while vocabulary values and payload literals are limited to 16,384 UTF-16 characters. Builders and constructors enforce these limits before retaining the corresponding collections. Event envelopes are limited to 262,144 UTF-16 characters and their embedded payload JSON to 196,608 UTF-16 characters. The public typed-payload codec enforces that same 196,608-character bound when called directly. These are character limits, not transport-byte limits; hosts must apply their own framing and byte limits. These bounds protect representation and memory use; they do not establish semantic correctness or authorize a payload.

## Acceptance criteria

1. Protocol and symbol identities are explicit and non-zero.
2. A definition rejects duplicate symbol IDs, names, or values within its declared vocabulary.
3. A protocol reference retains both protocol identity and symbol identity.
4. Resolution rejects references to a different protocol or undefined symbols.
5. Unknown literal values can remain literal rather than being assigned invented identities.
6. Deterministic descriptions do not depend on model output or endpoint behavior.
7. The core package does not require a provider SDK, network client, GUI framework, or host execution API.
8. Event schema identity/version and event-kind vocabulary are explicit; unsupported schema versions fail closed.
9. Typed factories/readers enforce supported event-kind/payload pairings and causal metadata consistency.
10. Candidate provenance distinguishes the candidate, event, tested checkout, workflow definition, run/attempt/job, and evidence digest.
11. Event envelopes remain claims and portable contracts; authentication, evidence verification, durable replay, authorization, and execution remain host-owned.

## Evidence and maturity

The statements above describe the current source model in ProtocolDefinition, ProtocolSymbol, ProtocolReference, ProtocolValue, ProtocolPayload, and ProtocolBuilder. Consult the [consuming guide](CONSUMING.md), [theory](THEORY.md), and [AI exchange guide](AI_EXCHANGE.md) for vocabulary usage; read the [Event Envelope v1 contract](EVENT_ENVELOPES.md) and [cross-repository conformance plan](CROSS_REPOSITORY_EVENT_CONFORMANCE.md) for typed message exchange. Source types include ProtocolDefinition, ProtocolSymbol, ProtocolReference, ProtocolValue, ProtocolPayload, ProtocolBuilder, ProtocolEventEnvelope, ProtocolCandidateProvenance, ProtocolEventPayloads, and ProtocolTypedEventEnvelope. This page does not claim that an LLM obeys the vocabulary or that a structurally valid payload is safe to act upon.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
