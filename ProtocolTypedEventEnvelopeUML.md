<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# ProtocolTypedEventEnvelope — UML and use cases

**Target:** `ProtocolTypedEventEnvelope`.  
**Evidence:** source-derived method/type relationships; use cases are authored from the public contract.

## Target-centered neighborhood

```mermaid
classDiagram
    class ProtocolTypedEventEnvelope {
      +Create(request) ProtocolEventEnvelope
      +Create(acknowledgement) ProtocolEventEnvelope
      +Create(sourceEvent, provenance) ProtocolEventEnvelope
      +Create(evaluation, provenance) ProtocolEventEnvelope
      +Create(gateTransition, provenance) ProtocolEventEnvelope
      +Create(notification, provenance) ProtocolEventEnvelope
      +Create(commandOutcome, idempotencyKey) ProtocolEventEnvelope
      +DeserializePayload<T>(envelope) T
    }
    class ProtocolEventEnvelope
    class ProtocolEventPayloadJson
    class ProtocolEventKind
    class ProtocolObserverRegistrationRequest
    class ProtocolObserverRegistrationAcknowledgement
    class ProtocolSourceEvent
    class ProtocolObserverEvaluation
    class ProtocolGateTransition
    class ProtocolDownstreamNotification
    class ProtocolCommandOutcome
    ProtocolTypedEventEnvelope ..> ProtocolEventEnvelope : constructs / validates
    ProtocolTypedEventEnvelope ..> ProtocolEventPayloadJson : JSON codec
    ProtocolTypedEventEnvelope ..> ProtocolEventKind : kind mapping
    ProtocolTypedEventEnvelope ..> ProtocolObserverRegistrationRequest
    ProtocolTypedEventEnvelope ..> ProtocolObserverRegistrationAcknowledgement
    ProtocolTypedEventEnvelope ..> ProtocolSourceEvent
    ProtocolTypedEventEnvelope ..> ProtocolObserverEvaluation
    ProtocolTypedEventEnvelope ..> ProtocolGateTransition
    ProtocolTypedEventEnvelope ..> ProtocolDownstreamNotification
    ProtocolTypedEventEnvelope ..> ProtocolCommandOutcome
```

## Use cases

### UC-TYPED-01 — Create a command outcome
- **Actor:** command host.
- **Goal:** publish an accepted, rejected, or completed outcome without allowing kind/payload drift.
- **Trigger:** host reports its decision or completion result.
- **Success:** factory maps the payload outcome to the corresponding event kind and requires an idempotency key.
- **Alternatives:** missing idempotency key, missing command ID for Accepted/Completed, missing rejection reason, or unsupported enum value fails.
- **Evidence:** `ProtocolEventContractConformanceTests` and `ProtocolEventPayloadTests`.

### UC-TYPED-02 — Read an inbound typed payload
- **Actor:** receiving host.
- **Goal:** verify that the JSON payload type agrees with the envelope event kind.
- **Trigger:** outer envelope has passed structural JSON validation.
- **Success:** typed reader returns the requested payload only when kind and causal metadata agree.
- **Alternatives:** unsupported payload type throws `NotSupportedException`; mismatched kind, gate supersession/revision, or notification revision throws `ArgumentException`.
- **Evidence:** `ProtocolEventContractConformanceTests` and `ProtocolEventPayloadTests`.

## Limits

The factory/reader guarantees local contract pairing only. It does not verify trust, scope, evidence truth, replay, ordering, authorization, or execution.

## Further reading

- [ProtocolTypedEventEnvelope source](ProtocolTypedEventEnvelope.cs)
- [ProtocolEventPayloads](ProtocolEventPayloads.md)
- [ProtocolSourceEventPayloads](ProtocolSourceEventPayloads.md)
- [Event Envelope v1](docs/EVENT_ENVELOPES.md)


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
