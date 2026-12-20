<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" />
  </a>
</p>

# Branch Reconciliation Ledger

**Review date:** 2026-12-20 UTC  
**Audited development checkpoint:** [e37886c637a7e6fc3a4188a0cf17b0eba4ae0f87](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/e37886c637a7e6fc3a4188a0cf17b0eba4ae0f87)  
**Live master head:** [a231db804becc94985eea594acbc8ebfd8f11fad](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/a231db804becc94985eea594acbc8ebfd8f11fad)  
**Branch inventory:** exactly `development` and `master`; no noncanonical branch exists.  
**Open pull requests:** none. Historical closed PRs remain closed; no open PR branch needs preservation review.  
**Compare:** `development` is 863 commits ahead and 54 behind `master` (`master...development`, GitHub compare API, 2026-12-20).  
**Latest verified Pages deployment:** [run #92](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/50597457456), source [700830bf34272fe1f4f3246a63bbd5c1c2a79396](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/700830bf34272fe1f4f3246a63bbd5c1c2a79396), artifact `17354521455`; fixture revision 1.5.0 / 19 scenarios.  
**Latest exact-head implementation checks:** Build/Test/Package [run #928](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/50597484798) and Sith Policy [run #586](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/50597484800) passed on `e37886c637a7e6fc3a4188a0cf17b0eba4ae0f87`. The .NET 10 suite passed 186 library tests plus 4 playground tests; build had zero warnings/errors; package creation and clean-consumer verification passed; NuGet publication was skipped.  
**Disposition:** preserve both branches. Histories remain intentionally diverged; no merge, reset, force-push, branch deletion, release, or NuGet publication is authorized by this audit.

## Current branch inventory

| Branch | Live tip at audit | Meaning | Disposition |
|---|---|---|---|
| `development` | `e37886c637a7e6fc3a4188a0cf17b0eba4ae0f87` | Active implementation, documentation, tests, and next candidate | Preserve; continue work here |
| `master` | `a231db804becc94985eea594acbc8ebfd8f11fad` | Published-package history / release baseline | Preserve; do not move to current development |

The permanent Sith target remains exactly these two refs. The live branch inventory was read from GitHub immediately before this audit. The compare result is intentionally diverged; ahead/behind counts describe ancestry, not work quality, package provenance, or a recommendation to reconcile histories.

## Published package and source provenance

The existing release ledger records `0.1.0-alpha.2` as the latest published prerelease and distinguishes it from the current .NET 10-only development candidate. The release-named commit `3a0bcc6f7b6c010d1e9598bd09f17ffd6c4e02de` is not, by itself, proof that the published package was built from that exact SHA. Preserve the source-to-package provenance caveat until authoritative publication workflow/artifact evidence establishes the exact source commit and artifact digest.

Current development targets .NET 10 only. Do not infer that the published alpha and current development have the same target frameworks or API surface. The release-readiness ledger in [#16](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/issues/16) remains the authoritative checklist; it is not publication authorization.

## Exact-head verification and deployment

- Source `e37886c637a7e6fc3a4188a0cf17b0eba4ae0f87`: Build/Test/Package [#928](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/50597484798) and Sith Policy [#586](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/50597484800) both succeeded.
- Build/Test/Package ran on .NET 10: 186 library tests and 4 playground tests passed; build reported zero warnings and zero errors; package creation, packaged documentation/API checks, and clean-consumer install/build passed. The `publish_nuget` job was skipped.
- Pages [#92](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/50597457456) successfully verified and deployed source `700830bf34272fe1f4f3246a63bbd5c1c2a79396`, artifact `17354521455`. It carries EventEnvelope fixture revision 1.5.0 / 19 scenarios. This site source precedes the latest documentation-only development commits; the deployed artifact is still the latest successful site revision.
- Pages is path-filtered to `docs/site/**` and `.github/workflows/pages.yml`; ordinary README/audit/ledger changes do not trigger a deployment. The Observatory is a pedagogical WebGL experience, not browser-executed .NET, a live registry, event telemetry, or an operational event broker. Independent human desktop/mobile visual acceptance remains outstanding.

## Event interoperability and ownership

ProtocolAi owns application-defined vocabulary identities and the typed, versioned EventEnvelope v1 contract. It does not own producer authentication, evidence verification, durable inbox/outbox storage, transport delivery/retries, deduplication, replay, authorization, policy, or workflow execution.

The remaining host-side interoperability work is tracked in [ProtocolAi #13](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/issues/13) and [CROSS_REPOSITORY_EVENT_CONFORMANCE.md](CROSS_REPOSITORY_EVENT_CONFORMANCE.md). ProtocolAi may provide shared fixtures and contract guidance; implementation and operational proof belong in the consuming hosts and their domain owners. GrammarAi vocabulary/identity coordination remains in [#14](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/issues/14) and [#15](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/issues/15). The operational-vocabulary abstraction decision in [#2](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/issues/2) is closed: the existing ProtocolDefinition/ProtocolBuilder model is sufficient; do not create a competing capability/registry abstraction without a new consumer test demonstrating a missing primitive.

## Owner deletion readiness

- **READY FOR OWNER DELETION:** None.
- **Preserve:** `TrentBest/TheSingularityWorkshop.ProtocolAi:development` and `TrentBest/TheSingularityWorkshop.ProtocolAi:master`.
- No noncanonical branches or open pull requests were found in this audit.

No branch deletion is requested or required. This ledger is evidence and recommendation, not authorization to delete branches, merge histories, publish packages, release, or deploy.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>

<p align="center">
  <a href="https://github.com/TrentBest">GitHub</a> ·
  <a href="https://coderlegion.com/">Coder Legion</a> ·
  <a href="https://www.patreon.com/c/TheSingularityWorkshop">Patreon</a> ·
  <a href="https://www.paypal.com/donate/?hosted_button_id=3Z7263LCQMV9J">PayPal</a>
  <br>
  <a href="https://github.com/TrentBest/FSM_API">FSM_API</a> ·
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization">FSM_Serialization</a> ·
  <a href="https://github.com/TrentBest/WebPage">WebPage</a>
</p>

<p align="center"><em>The Singularity Workshop — Tools for the curious, the bold, and the systemically inclined.</em><br><strong>Because state shouldn't be a mess.</strong><br><em>And because static boundaries are invitations to cause trouble.</em></p>
