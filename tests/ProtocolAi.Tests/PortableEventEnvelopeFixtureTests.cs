using TheSingularityWorkshop.ProtocolAi;
using Xunit;

namespace ProtocolAi.Tests;

public sealed class PortableEventEnvelopeFixtureTests
{
    private static string Fixture(string name) =>
        Path.Combine(AppContext.BaseDirectory, "Fixtures", "EventEnvelopeV1", name);

    [Fact]
    public void Portable_source_event_fixture_is_accepted_and_typed()
    {
        var envelope = ProtocolEventEnvelopeJson.Deserialize(
            File.ReadAllText(Fixture("valid-source-event.json")));

        Assert.Equal(ProtocolEventKind.SourceEvent, envelope.Kind);
        var payload = ProtocolTypedEventEnvelope.DeserializePayload<ProtocolSourceEvent>(envelope);
        Assert.Equal("github-actions", payload.SourceId);
        Assert.Equal("build-and-test.completed", payload.EventType);
        Assert.Equal(ProtocolSourceEventOutcome.Succeeded, payload.Outcome);
    }

    [Fact]
    public void Portable_command_completed_fixture_preserves_idempotency()
    {
        var envelope = ProtocolEventEnvelopeJson.Deserialize(
            File.ReadAllText(Fixture("valid-command-completed.json")));

        Assert.Equal(ProtocolEventKind.CommandCompleted, envelope.Kind);
        Assert.Equal("fixture-idempotency-001", envelope.IdempotencyKey);
        var payload = ProtocolTypedEventEnvelope.DeserializePayload<ProtocolCommandOutcome>(envelope);
        Assert.Equal(ProtocolCommandOutcomeKind.Completed, payload.Outcome);
        Assert.Equal("command-001", payload.CommandId);
    }

    [Fact]
    public void Portable_unsupported_schema_version_fixture_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => ProtocolEventEnvelopeJson.Deserialize(
            File.ReadAllText(Fixture("unsupported-schema-version.json"))));
    }

    [Fact]
    public void Portable_kind_payload_mismatch_fixture_is_rejected_by_typed_reader()
    {
        var envelope = ProtocolEventEnvelopeJson.Deserialize(
            File.ReadAllText(Fixture("kind-payload-mismatch.json")));

        Assert.Equal(ProtocolEventKind.ObserverEvaluation, envelope.Kind);
        Assert.Throws<ArgumentException>(() =>
            ProtocolTypedEventEnvelope.DeserializePayload<ProtocolObserverEvaluation>(envelope));
    }

    [Fact]
    public void Portable_duplicate_nested_payload_property_is_rejected_by_typed_reader()
    {
        var envelope = ProtocolEventEnvelopeJson.Deserialize(
            File.ReadAllText(Fixture("duplicate-nested-payload-property.json")));

        Assert.Equal(ProtocolEventKind.ObserverEvaluation, envelope.Kind);
        Assert.Throws<ArgumentException>(() =>
            ProtocolTypedEventEnvelope.DeserializePayload<ProtocolObserverEvaluation>(envelope));
    }

    [Fact]
    public void Portable_command_outcome_without_idempotency_key_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => ProtocolEventEnvelopeJson.Deserialize(
            File.ReadAllText(Fixture("command-outcome-missing-idempotency.json"))));
    }

    [Fact]
    public void Portable_source_event_with_malformed_evidence_digest_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => ProtocolEventEnvelopeJson.Deserialize(
            File.ReadAllText(Fixture("source-event-malformed-evidence-digest.json"))));
    }

    [Fact]
    public void Portable_duplicate_outer_envelope_property_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => ProtocolEventEnvelopeJson.Deserialize(
            File.ReadAllText(Fixture("duplicate-envelope-property.json"))));
    }

    [Fact]
    public void Portable_missing_occurrence_timestamp_is_rejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ProtocolEventEnvelopeJson.Deserialize(
            File.ReadAllText(Fixture("missing-occurrence-timestamp.json"))));
    }

    [Fact]
    public void Portable_gate_transition_without_causal_revision_is_rejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ProtocolEventEnvelopeJson.Deserialize(
            File.ReadAllText(Fixture("gate-transition-missing-causal-revision.json"))));
    }

    [Fact]
    public void Portable_self_causation_fixture_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => ProtocolEventEnvelopeJson.Deserialize(
            File.ReadAllText(Fixture("self-causation.json"))));
    }

    [Fact]
    public void Portable_self_supersession_fixture_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => ProtocolEventEnvelopeJson.Deserialize(
            File.ReadAllText(Fixture("self-supersession.json"))));
    }

    [Fact]
    public void Portable_fixture_manifest_pins_revision_and_unique_scenario_ids()
    {
        using var manifest = System.Text.Json.JsonDocument.Parse(
            File.ReadAllText(Fixture("manifest.json")));

        var root = manifest.RootElement;
        Assert.Equal("TheSingularityWorkshop.ProtocolAi.EventEnvelope",
            root.GetProperty("fixtureSet").GetString());
        Assert.Equal(1, root.GetProperty("schemaVersion").GetInt32());
        Assert.Equal("1.6.0", root.GetProperty("revision").GetString());

        var scenarios = root.GetProperty("scenarios").EnumerateArray().ToArray();
        Assert.Equal(20, scenarios.Length);
        Assert.Equal(20, scenarios.Select(x => x.GetProperty("id").GetString()).Distinct().Count());
        foreach (var scenario in scenarios)
            Assert.True(File.Exists(Fixture(scenario.GetProperty("file").GetString()!)));
    }
    [Fact]
    public void Portable_gate_transition_fixture_preserves_revision_and_supersession()
    {
        var envelope = ProtocolEventEnvelopeJson.Deserialize(
            File.ReadAllText(Fixture("valid-gate-transition.json")));

        Assert.Equal(ProtocolEventKind.GateTransition, envelope.Kind);
        Assert.Equal("fixture-work-001", envelope.CorrelationId);
        Assert.Equal("fixture-observer-evaluation-001", envelope.CausationId);
        Assert.Equal(8, envelope.CausalRevision);
        Assert.Equal("fixture-gate-transition-007", envelope.SupersedesMessageId);
        Assert.Equal(new string('a', 40), envelope.Provenance!.CandidateSha);

        var payload = ProtocolTypedEventEnvelope.DeserializePayload<ProtocolGateTransition>(envelope);
        Assert.Equal("CODE-RED", payload.GateId);
        Assert.Equal(ProtocolGateState.Satisfied, payload.State);
        Assert.Equal(8, payload.CausalRevision);
        Assert.Equal("fixture-observer-evaluation-001", payload.SourceMessageId);
        Assert.Equal(envelope.SupersedesMessageId, payload.SupersedesMessageId);
    }

    [Fact]
    public void Portable_downstream_notification_fixture_preserves_gate_handoff_correlation()
    {
        var gateEnvelope = ProtocolEventEnvelopeJson.Deserialize(
            File.ReadAllText(Fixture("valid-gate-transition.json")));
        var envelope = ProtocolEventEnvelopeJson.Deserialize(
            File.ReadAllText(Fixture("valid-downstream-notification.json")));

        Assert.Equal(ProtocolEventKind.DownstreamNotification, envelope.Kind);
        Assert.Equal(gateEnvelope.CorrelationId, envelope.CorrelationId);
        Assert.Equal(gateEnvelope.MessageId, envelope.CausationId);
        Assert.Equal(gateEnvelope.CausalRevision, envelope.CausalRevision);
        Assert.Equal(gateEnvelope.Provenance!.CandidateSha, envelope.Provenance!.CandidateSha);

        var payload = ProtocolTypedEventEnvelope.DeserializePayload<ProtocolDownstreamNotification>(envelope);
        Assert.Equal("owner/consumer", payload.ConsumerRepository);
        Assert.Equal("await-code-red", payload.AwaitId);
        Assert.Equal("CODE-RED", payload.GateId);
        Assert.Equal(ProtocolGateState.Satisfied, payload.State);
        Assert.Equal(8, payload.CausalRevision);
        Assert.Equal(gateEnvelope.MessageId, payload.GateTransitionMessageId);
    }


    [Fact]
    public void Portable_downstream_notification_revision_mismatch_is_rejected_by_typed_reader()
    {
        var envelope = ProtocolEventEnvelopeJson.Deserialize(
            File.ReadAllText(Fixture("downstream-notification-revision-mismatch.json")));

        Assert.Equal(ProtocolEventKind.DownstreamNotification, envelope.Kind);
        Assert.Equal(9, envelope.CausalRevision);
        Assert.Throws<ArgumentException>(() =>
            ProtocolTypedEventEnvelope.DeserializePayload<ProtocolDownstreamNotification>(envelope));
    }

    [Theory]
    [InlineData("valid-observer-registration-request.json", ProtocolEventKind.ObserverRegistrationRequested)]
    [InlineData("valid-observer-registration-acknowledgement.json", ProtocolEventKind.ObserverRegistrationAcknowledged)]
    [InlineData("valid-observer-evaluation.json", ProtocolEventKind.ObserverEvaluation)]
    [InlineData("valid-command-accepted.json", ProtocolEventKind.CommandAccepted)]
    [InlineData("valid-command-rejected.json", ProtocolEventKind.CommandRejected)]
    public void Portable_valid_fixture_for_each_remaining_event_kind_is_typed(
        string fileName, ProtocolEventKind expectedKind)
    {
        var envelope = ProtocolEventEnvelopeJson.Deserialize(File.ReadAllText(Fixture(fileName)));

        Assert.Equal(expectedKind, envelope.Kind);
        switch (expectedKind)
        {
            case ProtocolEventKind.ObserverRegistrationRequested:
                Assert.Equal("observer-001",
                    ProtocolTypedEventEnvelope.DeserializePayload<ProtocolObserverRegistrationRequest>(envelope).ObserverId);
                break;
            case ProtocolEventKind.ObserverRegistrationAcknowledged:
                Assert.Equal(ProtocolObserverRegistrationStatus.Accepted,
                    ProtocolTypedEventEnvelope.DeserializePayload<ProtocolObserverRegistrationAcknowledgement>(envelope).Status);
                break;
            case ProtocolEventKind.ObserverEvaluation:
                Assert.Equal(ProtocolEvaluationState.True,
                    ProtocolTypedEventEnvelope.DeserializePayload<ProtocolObserverEvaluation>(envelope).State);
                break;
            case ProtocolEventKind.CommandAccepted:
                Assert.Equal(ProtocolCommandOutcomeKind.Accepted,
                    ProtocolTypedEventEnvelope.DeserializePayload<ProtocolCommandOutcome>(envelope).Outcome);
                break;
            case ProtocolEventKind.CommandRejected:
                Assert.Equal(ProtocolCommandOutcomeKind.Rejected,
                    ProtocolTypedEventEnvelope.DeserializePayload<ProtocolCommandOutcome>(envelope).Outcome);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(expectedKind), expectedKind, null);
        }
    }


    public static IEnumerable<object[]> ManifestScenarios()
    {
        using var manifest = System.Text.Json.JsonDocument.Parse(
            File.ReadAllText(Fixture("manifest.json")));

        return manifest.RootElement.GetProperty("scenarios")
            .EnumerateArray()
            .Select(scenario => new object[]
            {
                scenario.GetProperty("id").GetString()!,
                scenario.GetProperty("file").GetString()!,
                scenario.GetProperty("expect").GetString()!
            })
            .ToArray();
    }

    [Theory]
    [MemberData(nameof(ManifestScenarios))]
    public void Manifest_declared_expectation_is_executed(
        string scenarioId, string fileName, string expectation)
    {
        var json = File.ReadAllText(Fixture(fileName));

        switch (expectation)
        {
            case "reject-envelope":
                Assert.ThrowsAny<Exception>(() => ProtocolEventEnvelopeJson.Deserialize(json));
                break;

            case "accept-envelope":
                _ = ProtocolEventEnvelopeJson.Deserialize(json);
                break;

            case "accept-envelope-reject-typed-payload":
            {
                var envelope = ProtocolEventEnvelopeJson.Deserialize(json);
                Assert.ThrowsAny<Exception>(() => DeserializeTypedPayload(envelope));
                break;
            }

            case "accept-envelope-and-typed-payload":
            {
                var envelope = ProtocolEventEnvelopeJson.Deserialize(json);
                DeserializeTypedPayload(envelope);
                break;
            }

            default:
                throw new InvalidOperationException(
                    $"Fixture scenario '{scenarioId}' declares unknown expectation '{expectation}'.");
        }
    }

    private static void DeserializeTypedPayload(ProtocolEventEnvelope envelope)
    {
        switch (envelope.Kind)
        {
            case ProtocolEventKind.ObserverRegistrationRequested:
                _ = ProtocolTypedEventEnvelope.DeserializePayload<ProtocolObserverRegistrationRequest>(envelope);
                break;
            case ProtocolEventKind.ObserverRegistrationAcknowledged:
                _ = ProtocolTypedEventEnvelope.DeserializePayload<ProtocolObserverRegistrationAcknowledgement>(envelope);
                break;
            case ProtocolEventKind.SourceEvent:
                _ = ProtocolTypedEventEnvelope.DeserializePayload<ProtocolSourceEvent>(envelope);
                break;
            case ProtocolEventKind.ObserverEvaluation:
                _ = ProtocolTypedEventEnvelope.DeserializePayload<ProtocolObserverEvaluation>(envelope);
                break;
            case ProtocolEventKind.GateTransition:
                _ = ProtocolTypedEventEnvelope.DeserializePayload<ProtocolGateTransition>(envelope);
                break;
            case ProtocolEventKind.DownstreamNotification:
                _ = ProtocolTypedEventEnvelope.DeserializePayload<ProtocolDownstreamNotification>(envelope);
                break;
            case ProtocolEventKind.CommandAccepted:
            case ProtocolEventKind.CommandRejected:
            case ProtocolEventKind.CommandCompleted:
                _ = ProtocolTypedEventEnvelope.DeserializePayload<ProtocolCommandOutcome>(envelope);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(envelope), envelope.Kind, "Unsupported event kind.");
        }
    }
}
