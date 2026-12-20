<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated workshop moniker" width="720" />
  </a>
</p>

# Branch Reconciliation Ledger

**Review date:** 2026-12-20 UTC  
**Audited development checkpoint:** [c7ff19c6ad6796b3b00937ceffb442519ef31eb7](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/c7ff19c6ad6796b3b00937ceffb442519ef31eb7)  
**Live master head:** [a231db804becc94985eea594acbc8ebfd8f11fad](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/a231db804becc94985eea594acbc8ebfd8f11fad)  
**Branch inventory:** exactly `development` and `master`; no noncanonical branch exists.  
**Open pull requests:** none. Historical closed PRs remain closed; no open PR branch needs preservation review.  
**Compare:** `development` is 844 commits ahead and 54 behind `master` (`master...development`, GitHub compare API, 2026-12-20).  
**Latest verified Pages deployment:** [run #87](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/50594901792), source [80b8e20066cb29d61fe44be66f8239493b81f299](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/80b8e20066cb29d61fe44be66f8239493b81f299), artifact `17352969702`.  
**Latest exact-head implementation checks at audit time:** [Build/Test/Package run 50594901490](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/50594901490) and [Sith run 50594901482](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/50594901482) passed on `80b8e200...`. Development subsequently advanced to `c7ff19c6...`; Build/Test/Package run [50597187350](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/50597187350) and Sith run [50597187381](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/50597187381) were still running when this audit was prepared. Do not treat the earlier green runs as exact-head evidence for `c7ff19c6...`.  
**Disposition:** preserve both branches. Histories remain intentionally diverged; no merge, reset, force-push, branch deletion, release, or NuGet publication is authorized by this audit.

## Current branch inventory

| Branch | Live tip at audit | Meaning | Disposition |
|---|---|---|---|
| `development` | `c7ff19c6ad6796b3b00937ceffb442519ef31eb7` | Active implementation, documentation, tests, and next candidate | Preserve; continue work here |
| `master` | `a231db804becc94985eea594acbc8ebfd8f11fad` | Published-package history / release baseline | Preserve; do not move to current development |

The permanent Sith target remains exactly these two refs. The live branch inventory was read from GitHub immediately before this audit. The compare result is intentionally diverged; ahead/behind counts describe ancestry, not work quality, package provenance, or a recommendation to reconcile histories.

## Published package and source provenance

The existing release ledger records `0.1.0-alpha.2` as the latest published prerelease and distinguishes it from the current .NET 10-only development candidate. The release-named commit `3a0bcc6f7b6c010d1e9598bd09f17ffd6c4e02de` is not, by itself, proof that the published package was built from that exact SHA. Preserve the existing provenance caveat until authoritative publication workflow/artifact evidence establishes the exact source commit and artifact digest.

Current development targets .NET 10 only. Do not infer that the published alpha and current development have the same target frameworks or API surface. The release-readiness ledger in [#16](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/issues/16) remains the authoritative checklist; it is not publication authorization.

## Exact-head verification

- Source `80b8e20066cb29d61fe44be66f8239493b81f299`: Build/Test/Package [50594901490](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/50594901490), Sith [50594901482](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/50594901482), and Pages [50594901792](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/50594901792) all completed successfully.
- Source `c7ff19c6ad6796b3b00937ceffb442519ef31eb7`: Build/Test/Package [50597187350](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/50597187350) and Sith [50597187381](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/50597187381) were in progress at audit time. These are the current development checks; the prior successful runs are not substitutes.
- Pages is path-filtered to `docs/site/**` and `.github/workflows/pages.yml`. The current source-only test increment does not change the published site artifact. The last successful Pages deployment therefore remains source `80b8e200...` / run #87 until a subsequent site/workflow change is committed and deployed.

The Pages destination is the [ProtocolAi Identity & Event Observatory](https://trentbest.github.io/TheSingularityWorkshop.ProtocolAi/), a first-person WebGL teaching experience for six contract concerns: Define, Address, Preserve, Reject, Correlate, and Handoff. Its C# exhibits and links are pedagogical/source-linked evidence, not browser-executed .NET, live registry state, event telemetry, or an operational event broker. Independent human desktop/mobile visual acceptance remains outstanding.

## Event interoperability and ownership

ProtocolAi owns application-defined vocabulary identities and the typed, versioned EventEnvelope v1 contract. It does not own producer authentication, evidence verification, durable inbox/outbox storage, transport delivery/retries, deduplication, replay, authorization, policy, or workflow execution.

The remaining host-side interoperability work is tracked in [ProtocolAi #13](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/issues/13) and [CROSS_REPOSITORY_EVENT_CONFORMANCE.md](CROSS_REPOSITORY_EVENT_CONFORMANCE.md). ProtocolAi may provide shared fixtures and contract guidance; implementation and operational proof belong in the consuming hosts and their domain owners. GrammarAi vocabulary/identity coordination remains in [#14](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/issues/14) and [#15](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/issues/15). The operational-vocabulary abstraction decision in [#2](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/issues/2) is closed: the existing ProtocolDefinition/ProtocolBuilder model is sufficient; do not create a competing capability/registry abstraction without a new consumer test demonstrating a missing primitive.

StoryBuilder's shared-universe coordination is tracked in [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21). ProtocolAi supplies technical truth and its specialist destination; StoryBuilder owns shared narrative canon/continuity; deployment remains governed by the owning Pages workflow. ProtocolAi must consume canonical StoryBuilder IDs rather than mint a parallel narrative model.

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
