<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# ProtocolEventPayloads — typed observer, gate, and command contracts

**Source:** [ProtocolEventPayloads.cs](ProtocolEventPayloads.cs)  
**Tests:** [ProtocolEventPayloadTests.cs](tests/ProtocolAi.Tests/ProtocolEventPayloadTests.cs), [ProtocolEventContractConformanceTests.cs](tests/ProtocolAi.Tests/ProtocolEventContractConformanceTests.cs)  
**Wire contract:** [Event Envelope v1](docs/EVENT_ENVELOPES.md)

## 01 — What

This file defines the shared enums and typed payloads used by ProtocolAi EventEnvelope v1:

- Lifecycle/status: `ProtocolObserverLifecycle`, `ProtocolObserverRegistrationStatus`.
- Evaluation/gate states: `ProtocolEvaluationState`, `ProtocolGateState`.
- Command outcome: `ProtocolCommandOutcomeKind`.
- Payload records: `ProtocolObserverRegistrationRequest`, `ProtocolObserverRegistrationAcknowledgement`, `ProtocolObserverEvaluation`, `ProtocolGateTransition`, and `ProtocolCommandOutcome`.
- `ProtocolEventPayloadJson`: the typed JSON payload codec.

## 02 — Why

A boolean cannot safely represent every evaluation state. Missing information is not false, and an incomplete evaluation is not success. Likewise, an accepted command proposal, a rejected proposal, and a completed command are different outcomes and must not collapse into one status.

The payloads preserve those distinctions in a bounded, serializable form. They report host decisions; they do not make those decisions authoritative or safe.

## 03 — How

| Contract | Important fields / invariant |
|---|---|
| Observer registration request | Observer ID, scope, protocol version, requested lifecycle; lifecycle defaults to Active |
| Registration acknowledgement | Echoes observer/scope/version; Rejected requires a reason |
| Observer evaluation | Observer, predicate/version, input message, True / False / Unknown / Incomplete, required reason |
| Gate transition | Gate/version, state, positive causal revision, source message, predicate, reason, optional superseded message |
| Command outcome | Accepted requires a command ID; Rejected requires a reason; Completed requires a command ID |

Required strings are nonblank and bounded. Enum values must be defined. The event payload JSON codec uses camel-case property names and string enum tokens. Direct typed-payload deserialization also rejects JSON above the envelope's 196,608-character payload limit before parsing, so callers cannot bypass the same resource bound by invoking the codec directly. Required enum-valued properties must be present; numeric enum tokens, unknown enum names, malformed JSON, and duplicate properties—including nested duplicate properties—are rejected. `requestedLifecycle` is the one optional enum property and defaults to `Active`.

The typed payload reader recursively rejects duplicate JSON property names. The envelope reader alone does not recursively validate the typed payload; consumers should use the typed reader before interpreting the message.

## 04 — See it in a minute

The states are deliberately not Boolean:

| Evaluation | Meaning | Is success? |
|---|---|---|
| `True` | Predicate evaluated true | Depends on host policy |
| `False` | Predicate evaluated false | No |
| `Unknown` | Information is insufficient | No |
| `Incomplete` | Required information is missing | No |

The conformance tests round-trip every typed event payload through its envelope and verify mismatched command outcome kinds, missing enum fields, numeric enum tokens, unknown enum names, and causal metadata mismatches.

## 05 — Choose your next step

- [Event Envelope v1](docs/EVENT_ENVELOPES.md) defines the normative event semantics.
- [ProtocolSourceEventPayloads](ProtocolSourceEventPayloads.md) covers source outcomes and downstream notifications.
- [ProtocolTypedEventEnvelope](ProtocolTypedEventEnvelope.md) binds these records to event kinds.
- Tests: [ProtocolEventPayloadTests.cs](tests/ProtocolAi.Tests/ProtocolEventPayloadTests.cs) and [ProtocolEventContractConformanceTests.cs](tests/ProtocolAi.Tests/ProtocolEventContractConformanceTests.cs).


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
