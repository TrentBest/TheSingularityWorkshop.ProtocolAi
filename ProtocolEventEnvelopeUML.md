<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# Protocol Event Envelope — UML and use cases

**Target:** `ProtocolEventEnvelope` and its typed event contract neighborhood.  
**Evidence:** source-derived relationships from the current `development` source; semantic meaning and use cases are human-authored from the contract.

## Class neighborhood

```mermaid
classDiagram
    class ProtocolEventEnvelope {
      +string Schema
      +int SchemaVersion
      +string MessageId
      +string CorrelationId
      +string CausationId
      +string IdempotencyKey
      +string ProducerId
      +ProtocolEventKind Kind
      +DateTimeOffset OccurredAt
      +ProtocolCandidateProvenance Provenance
      +long CausalRevision
      +string SupersedesMessageId
      +string PayloadJson
    }
    class ProtocolCandidateProvenance
    class ProtocolEventKind
    class ProtocolEventEnvelopeJson
    class ProtocolTypedEventEnvelope
    class ProtocolEventPayloadJson
    class ProtocolSourceEvent
    class ProtocolGateTransition
    class ProtocolDownstreamNotification
    ProtocolEventEnvelope --> ProtocolEventKind : kind
    ProtocolEventEnvelope --> ProtocolCandidateProvenance : optional provenance
    ProtocolEventEnvelopeJson ..> ProtocolEventEnvelope : serializes / validates
    ProtocolTypedEventEnvelope ..> ProtocolEventEnvelope : creates / reads
    ProtocolTypedEventEnvelope ..> ProtocolEventPayloadJson : typed payload codec
    ProtocolTypedEventEnvelope ..> ProtocolSourceEvent : supported payload
    ProtocolTypedEventEnvelope ..> ProtocolGateTransition : supported payload
    ProtocolTypedEventEnvelope ..> ProtocolDownstreamNotification : supported payload
```

The payload is stored as JSON text in the envelope. The typed payload classes are not object references held by `ProtocolEventEnvelope`; the typed factory/reader provides the explicit conversion boundary.

## Sequence: typed source event

```mermaid
sequenceDiagram
    participant Source as Source system / host
    participant Factory as ProtocolTypedEventEnvelope
    participant Envelope as ProtocolEventEnvelope
    participant Codec as ProtocolEventEnvelopeJson
    participant Receiver as Receiving host
    Source->>Factory: Create(source payload, provenance)
    Factory->>Envelope: bind SourceEvent + payload JSON
    Source->>Codec: Serialize(envelope)
    Codec-->>Source: versioned JSON
    Source->>Receiver: transport is host-owned
    Receiver->>Codec: Deserialize(JSON)
    Codec-->>Receiver: validated outer envelope
    Receiver->>Factory: DeserializePayload<ProtocolSourceEvent>
    Factory-->>Receiver: typed payload / kind checks
    Note over Receiver: Authenticate producer and verify evidence independently
```

## Use cases

### UC-EV-01 — Correlate a source event to one candidate
- **Actor:** source adapter / host.
- **Goal:** report a source outcome with explicit candidate and workflow provenance.
- **Trigger:** a build/test or other source workflow completes.
- **Success:** the receiver obtains a structurally valid envelope and can independently verify its claims.
- **Alternatives:** malformed SHA/digest, missing required provenance, unsupported schema version, invalid event kind, or missing payload fields fail validation.
- **Evidence:** `ProtocolEventEnvelopeTests`, `ProtocolEventPayloadTests`, and `ProtocolEventContractConformanceTests`.

### UC-EV-02 — Ask a downstream consumer to reevaluate
- **Actor:** host that owns a gate transition.
- **Goal:** notify a dependent repository that its prerequisites may have changed.
- **Trigger:** a versioned gate transition is committed by the host.
- **Success:** notification identifies the consumer, await identity, gate revision, and triggering transition; receiver reevaluates locally.
- **Alternatives:** non-positive revision or envelope/payload revision mismatch is rejected; notification never authorizes the consumer.
- **Evidence:** `ProtocolEventPayloadTests` and `ProtocolEventContractConformanceTests`.

## Limits

This diagram describes the typed contract boundary, not an implemented broker, delivery service, durable inbox/outbox, replay ledger, evidence verifier, CI evaluator, authorization system, or workflow engine. The host owns those capabilities. A successful serialization/build does not prove interoperability with another repository.

## Further reading

- [Event Envelope v1](docs/EVENT_ENVELOPES.md)
- [Cross-Repository Event Conformance](docs/CROSS_REPOSITORY_EVENT_CONFORMANCE.md)
- [ProtocolEventEnvelope source](ProtocolEventEnvelope.cs)
- [Typed event factory source](ProtocolTypedEventEnvelope.cs)


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
