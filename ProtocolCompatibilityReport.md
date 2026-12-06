<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# ProtocolCompatibilityReport — structural vocabulary evolution

**Source:** [ProtocolCompatibilityReport.cs](ProtocolCompatibilityReport.cs), [ProtocolDefinition.cs](ProtocolDefinition.cs)  
**Tests:** [ProtocolDefinitionTests.cs](tests/ProtocolAi.Tests/ProtocolDefinitionTests.cs)

## 01 — What

`ProtocolCompatibilityReport` is the immutable result returned by `ProtocolDefinition.CompareCompatibility(candidate)`. It contains ordered `ProtocolCompatibilityIssue` records and exposes `IsCompatible`.

The related `ProtocolCompatibilityIssueCode` enum distinguishes:
- `ProtocolIdChanged`
- `SymbolRemoved`
- `SymbolDefinitionChanged`

## 02 — Why

A stable integer is useful only when its application-owned meaning is preserved. A new candidate definition should therefore be compared against the previously accepted baseline before a host adopts it.

## 03 — How

The baseline definition compares its protocol ID with the candidate. If the protocol ID differs, the report contains that issue and returns. Otherwise, each baseline symbol ID must still exist with the same name and literal value. New symbol IDs are compatible under this structural check.

This is deliberately narrower than a semantic compatibility proof. The method cannot know whether the application changed the real-world meaning behind an unchanged name/value pair, whether external consumers depend on undocumented behavior, or whether a host should approve the candidate.

## 04 — See it in a minute

```csharp
var report = publishedDefinition.CompareCompatibility(candidateDefinition);
if (!report.IsCompatible)
{
    foreach (var issue in report.Issues)
        Console.WriteLine($"{issue.Code}: {issue.Message}");
}
```

The comparison is implemented in source and covered by `ProtocolDefinitionTests.cs`. Adding a symbol does not itself prove a release is safe; the application still owns identity lifecycle and publication decisions.

## 05 — Choose your next step

- [ProtocolDefinition](ProtocolDefinition.md) explains vocabulary construction and resolution.
- [Identity lifecycle](docs/IDENTITY_LIFECYCLE.md) explains stable IDs and safe evolution.
- [ProtocolDefinition UML](ProtocolDefinitionUML.md) maps the compatibility report relationship.


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
