<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# FSM_API adoption badge — execution ownership and validation

## What the badge says

ProtocolAi has two different execution facts, and the badge keeps them independent:

- **Playground driver:** `samples/ProtocolAi.Playground` creates an FSM_API definition and handle, then explicitly advances that handle with `FSMHandle.Update(ProcessingGroup)`. The animated gears represent this owned stepping path.
- **Core package independent:** `TheSingularityWorkshop.ProtocolAi.csproj` has no FSM_API project or package reference. The badge must not imply that the core NuGet library requires FSM_API.

The visual gear state is a classification, not a build indicator. A successful build must never start or accelerate the gears. Reduced-motion preferences disable animation; the static artwork remains legible without animation.

## Exact-head validation

The separate **FSM_API validation** workflow is a fail-closed evidence gate. On each `development` push it waits for the required workflows on that exact 40-character commit SHA:

1. Build workflow `.github/workflows/build.yml`: `build-and-test` and `Verify live Sith compliance` must both complete successfully.
2. Sith Policy workflow `.github/workflows/sith-policy.yml`: `Evaluate permanent branch policy` must complete successfully.

The verifier checks the workflow ID, workflow-definition path, push event, `development` branch, exact head SHA, completed conclusion, and complete expected job inventory. Missing, pending, failed, skipped, stale, wrong-branch, or mismatched required evidence blocks the result. It also requires the deliberately disabled `publish_nuget` job to remain skipped; package publication is not a validation signal and must remain frozen.

Pages deployment is deliberately excluded. It is a publication/presentation operation, not a source-validation gate. NuGet publication is excluded and remains disabled. The validation badge is the GitHub Actions status for this exact-head verifier, not the README's ordinary branch-level Build shield.

## Ownership boundary

ProtocolAi owns vocabulary identity and typed event-contract semantics. FSM_API owns the FSM lifecycle/API. The playground owns its explicit stepping loop. The core library remains provider-neutral. No runtime dependency or duplicate FSM abstraction is introduced by this badge.

## Evidence and limitations

The workflow verifies GitHub Actions evidence for the exact pushed source revision. It does not prove that a visitor has manually accepted the Pages experience, that a remote host is interoperable, or that a package has been published. Those are separate claims with separate evidence owners.

Related work:
- [ProtocolAi #19 — compact FSM_API badge and execution classification](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/issues/19)
- [StoryBuilder #21 — unified Workshop universe coordination](https://github.com/TrentBest/StoryBuilder/issues/21)

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
