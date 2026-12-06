<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# ProtocolTypedEventEnvelope — safe typed construction and reading

**Source:** [ProtocolTypedEventEnvelope.cs](ProtocolTypedEventEnvelope.cs)  
**Tests:** [ProtocolEventContractConformanceTests.cs](tests/ProtocolAi.Tests/ProtocolEventContractConformanceTests.cs), [ProtocolEventPayloadTests.cs](tests/ProtocolAi.Tests/ProtocolEventPayloadTests.cs)

## 01 — What

`ProtocolTypedEventEnvelope` is the factory/reader seam between a typed event payload and the generic `ProtocolEventEnvelope`. It prevents supported payload types from being silently paired with unrelated event kinds.

## 02 — Why

The outer envelope needs a stable event kind, while each kind has its own payload shape. If callers choose those independently, a syntactically valid message can carry a semantically mismatched payload. The typed factory centralizes the mapping; the typed reader checks the mapping again when receiving a message.

## 03 — How

- `Create` overloads accept each supported payload type and select its matching event kind.
- Source events, evaluations, gate transitions, and downstream notifications require candidate provenance.
- Command outcomes map Accepted / Rejected / Completed to three distinct event kinds and require an idempotency key.
- Gate and downstream payloads populate envelope causal metadata from their typed fields.
- `DeserializePayload<T>` parses the typed payload, checks the expected event kind, and verifies gate supersession/revision or downstream revision consistency.
- Unsupported payload types throw `NotSupportedException`; a mismatched kind or causal metadata throws `ArgumentException`.

The typed API validates local contract structure only. It does not authenticate the sender, validate remote scope, check provenance against GitHub, order messages, deduplicate delivery, persist replay state, authorize, or execute.

## 04 — See it in a minute

```csharp
var outcome = new ProtocolCommandOutcome(
    ProtocolCommandOutcomeKind.Rejected,
    proposalId: "proposal-42",
    commandId: null,
    reason: "Host policy rejected the proposal.");

var envelope = ProtocolTypedEventEnvelope.Create(
    "message-42", "correlation-42", "command-host",
    outcome, DateTimeOffset.UtcNow, idempotencyKey: "proposal-42");

var restored = ProtocolTypedEventEnvelope.DeserializePayload<ProtocolCommandOutcome>(envelope);
// restored.Outcome == ProtocolCommandOutcomeKind.Rejected
```

This example demonstrates message shape, not a real CommandAi/host integration. The host must still decide whether the reported outcome is authentic and what it means.

## 05 — Choose your next step

- [ProtocolEventEnvelope](ProtocolEventEnvelope.md) defines the outer message and provenance contract.
- [ProtocolEventPayloads](ProtocolEventPayloads.md) defines payload semantics.
- [ProtocolSourceEventPayloads](ProtocolSourceEventPayloads.md) defines source and downstream payloads.
- [Cross-Repository Event Conformance](docs/CROSS_REPOSITORY_EVENT_CONFORMANCE.md) defines the host-side evidence still required.


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
