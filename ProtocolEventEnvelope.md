<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# ProtocolEventEnvelope — wire identity and provenance

**Source:** [ProtocolEventEnvelope.cs](ProtocolEventEnvelope.cs)  
**Tests:** [ProtocolEventEnvelopeTests.cs](tests/ProtocolAi.Tests/ProtocolEventEnvelopeTests.cs), [ProtocolEventContractConformanceTests.cs](tests/ProtocolAi.Tests/ProtocolEventContractConformanceTests.cs)  
**Contract:** [Event Envelope v1](docs/EVENT_ENVELOPES.md)

## 01 — What

This source file defines four related public contracts:

- `ProtocolEventKind` — the closed v1 event-kind vocabulary.
- `ProtocolCandidateProvenance` — exact-candidate and evidence identity claims.
- `ProtocolEventEnvelope` — the versioned message boundary.
- `ProtocolEventEnvelopeJson` — the v1 JSON serializer and outer-envelope reader.

An envelope carries schema identity/version, message and correlation IDs, optional causation and idempotency IDs, asserted producer identity, event kind, UTC occurrence time, optional candidate provenance, causal revision/supersession metadata, and a JSON-object payload.

## 02 — Why

Cross-repository messages need stable correlation and revision identity. A message must distinguish the candidate being discussed from the event that reported it, the checkout actually tested, and the workflow definition that ran. A generic JSON object alone does not provide those distinctions.

The envelope makes those claims explicit without pretending to authenticate them. A SHA, run ID, producer name, or evidence digest supplied by a message is still an assertion until the receiving host independently checks it.

## 03 — How

### Event kinds

V1 is a closed set:

| Kind | Meaning |
|---|---|
| `ObserverRegistrationRequested` | Request to register or change an observer |
| `ObserverRegistrationAcknowledged` | Host acknowledgement or rejection |
| `SourceEvent` | Source system reports an outcome |
| `ObserverEvaluation` | Explicit True / False / Unknown / Incomplete result |
| `GateTransition` | Versioned gate state transition |
| `DownstreamNotification` | Ask a consumer to reevaluate its own prerequisites |
| `CommandAccepted`, `CommandRejected`, `CommandCompleted` | Distinct command outcome stages |

Do not treat v1 as a universal event bus or add arbitrary domain lifecycle events to it.

### Conditional metadata

- Source events, observer evaluations, gate transitions, and downstream notifications require `ProtocolCandidateProvenance`.
- Gate transitions and downstream notifications require a positive causal revision.
- Only gate transitions may name a superseded message.
- Command outcome kinds require an idempotency key.
- The occurrence timestamp must be non-default and is normalized to UTC.

### Candidate provenance

The provenance object keeps repository, candidate ref/SHA, event SHA, tested-checkout SHA, workflow-definition ref/SHA, workflow run/attempt, observed job identity, evidence reference, and SHA-256 evidence digest separate. Repository identities use canonical GitHub owner/name syntax: owner names are 1–39 ASCII alphanumeric/hyphen characters, start and end alphanumeric, and cannot contain consecutive hyphens; repository names are at most 100 ASCII alphanumeric, hyphen, underscore, or period characters, cannot start or end with a period, and cannot contain whitespace or path separators. Git object IDs must be full 40- or 64-character hexadecimal values; the digest must be 64 hexadecimal characters.

### JSON boundary

`ProtocolEventEnvelopeJson.Serialize` writes the current schema. `Deserialize` checks the outer object, explicit string-valued `kind`, duplicate properties, schema identifier/version, required envelope values, provenance shape, and the constructor's metadata rules.

The outer reader treats `PayloadJson` as an opaque JSON object string. It does **not** prove that the payload matches the event kind. Use `ProtocolTypedEventEnvelope.DeserializePayload<T>` for typed payload validation.

Resource limits are 262,144 UTF-16 characters for the serialized envelope and 196,608 UTF-16 characters for the embedded payload JSON. These are character limits, not transport-byte limits.

## 04 — See it in a minute

A typed factory binds a payload to its event kind:

```csharp
var source = new ProtocolSourceEvent(
    "ci", "build.completed", "owner/repository@candidate",
    ProtocolSourceEventOutcome.Succeeded, "Build completed.");

var envelope = ProtocolTypedEventEnvelope.Create(
    "message-1", "correlation-1", "ci-host",
    source, DateTimeOffset.UtcNow, provenance);

var json = ProtocolEventEnvelopeJson.Serialize(envelope);
var restoredEnvelope = ProtocolEventEnvelopeJson.Deserialize(json);
var restoredSource =
    ProtocolTypedEventEnvelope.DeserializePayload<ProtocolSourceEvent>(restoredEnvelope);
```

This example is **Source-checked**; the contract conformance suite exercises typed round trips for every supported event kind. The receiving host must still authenticate the producer, retrieve and verify evidence, enforce scope, and implement durable replay/deduplication.

## 05 — Choose your next step

- Read the normative [Event Envelope v1 contract](docs/EVENT_ENVELOPES.md).
- Inspect [typed payloads](ProtocolEventPayloads.md) and [typed factories/readers](ProtocolTypedEventEnvelope.md).
- Review the [cross-repository conformance plan](docs/CROSS_REPOSITORY_EVENT_CONFORMANCE.md) before claiming host interoperability.
- Tests: [outer envelope](tests/ProtocolAi.Tests/ProtocolEventEnvelopeTests.cs) and [typed conformance](tests/ProtocolAi.Tests/ProtocolEventContractConformanceTests.cs).


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
