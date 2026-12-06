<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# ProtocolSourceEventPayloads — source outcomes and downstream handoffs

**Source:** [ProtocolSourceEventPayloads.cs](ProtocolSourceEventPayloads.cs)  
**Tests:** [ProtocolEventPayloadTests.cs](tests/ProtocolAi.Tests/ProtocolEventPayloadTests.cs), [ProtocolEventContractConformanceTests.cs](tests/ProtocolAi.Tests/ProtocolEventContractConformanceTests.cs)

## 01 — What

This file defines:

- `ProtocolSourceEventOutcome`: Succeeded, Failed, Cancelled, or Unknown.
- `ProtocolSourceEvent`: a bounded summary of an event reported by a source system.
- `ProtocolDownstreamNotification`: a versioned notice asking a consumer to reevaluate its own prerequisites.

The source event carries source ID, event type, subject, outcome, and summary. Exact candidate/workflow/evidence identities are carried separately by the envelope's `ProtocolCandidateProvenance`.

## 02 — Why

A source system's reported result and the evidence that could substantiate it are different things. A source event can say that a build succeeded; it does not prove the build ran against the candidate or workflow expected by the receiver.

A downstream notification should prompt local reevaluation, not act as a remote permission grant. The consumer owns its own current candidate, policy, and prerequisites.

## 03 — How

`ProtocolSourceEvent` validates nonblank bounded strings and a defined outcome enum. Its subject is descriptive; it is not parsed as an authoritative GitHub identity. Evidence remains external and must be independently retrieved and verified by the host.

`ProtocolDownstreamNotification` identifies the notification, consumer repository, await ID, gate/version/state, positive causal revision, triggering gate-transition message, and reason. Repository identity is validated using the repository identity helper. Its envelope requires matching positive causal-revision metadata and exact-candidate provenance; the typed reader verifies that the envelope revision equals the payload revision.

## 04 — See it in a minute

A downstream notice means “check your own prerequisites again,” not “proceed”:

```text
provider reports a gate transition
          |
          v
ProtocolAi carries a typed downstream notification
          |
          v
consumer host retrieves its own current state/evidence
          |
          v
consumer evaluates its own policy and prerequisites
```

This is a contract illustration, not a live transport or integration trace. The typed contract suite verifies source-event and downstream-notification round trips, required provenance, repository validation, and causal-revision agreement.

## 05 — Choose your next step

- [Event Envelope v1](docs/EVENT_ENVELOPES.md) explains evidence and causal semantics.
- [Cross-Repository Event Conformance](docs/CROSS_REPOSITORY_EVENT_CONFORMANCE.md) lists host-owned proof requirements.
- [ProtocolEventPayloads](ProtocolEventPayloads.md) covers observer and command outcomes.


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
