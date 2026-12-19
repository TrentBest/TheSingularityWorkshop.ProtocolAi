<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated workshop moniker" width="720" />
  </a>
</p>

# Branch Reconciliation Ledger

**Review date:** 2026-12-18 UTC  
**Audited development checkpoint:** [684bcb3a4b8655b29e0dbe7f3dddede8c0ddfbe6](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/684bcb3a4b8655b29e0dbe7f3dddede8c0ddfbe6)  
**Live master head:** [66ed4cea875781d213a7b19217d5703382cd7991](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/66ed4cea875781d213a7b19217d5703382cd7991)  
**Branch inventory:** exactly `development` and `master`; no noncanonical branch exists.  
**Open pull requests:** none at the time of this audit.  
**Compare:** `development` is 811 commits ahead and 53 behind `master` (`master...development`, GitHub compare API, 2026-12-18).  
**Latest completed exact-head checks:** Build/Test/Package [#870](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/50421298477), Sith Policy [#527](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/50421298431), and Pages [#69](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/50421298798) passed on source [61bf3bc](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/61bf3bc40fa157b5900cd0c08471d3f776fa793f). Current documentation-only head `684bcb3` has Build/Test/Package #876 and Sith #533 pending; no result is claimed for those runs.  
**Disposition:** preserve both branches. Histories remain intentionally diverged; no merge, reset, force-push, branch deletion, release, or NuGet publication is authorized by this audit. Pages' latest completed deployment is [61bf3bc](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/61bf3bc40fa157b5900cd0c08471f3f776fa793f) / run [#69](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/50421298798); Build/Test/Package #870 and Sith #527 passed on that same source.

## Current branch inventory

| Branch | Live tip at audit | Meaning | Disposition |
|---|---|---|---|
| `development` | `684bcb3a4b8655b29e0dbe7f3dddede8c0ddfbe6` | Active implementation, documentation, tests, and next candidate | Preserve; continue work here |
| `master` | `66ed4cea875781d213a7b19217d5703382cd7991` | Published-package history / release baseline | Preserve; do not move to current development |

The permanent Sith target remains exactly these two refs. The live GitHub branch inventory contains only `development` and `master`. The latest completed exact-head Build/Test/Package #870 and Sith #527 passed on `61bf3bc`; the latest documentation-only checkpoint `684bcb3` has Build/Test/Package #876 and Sith #533 pending.

The histories are intentionally diverged. Do not merge, reset, force-push, or rewrite `master` to make the graph appear simpler. The ahead/behind counts describe Git ancestry, not work quality, package provenance, or a recommendation to reconcile the histories.

## Published package and source provenance

The [NuGet Gallery](https://www.nuget.org/packages/TheSingularityWorkshop.ProtocolAi) currently lists `0.1.0-alpha.2` as the latest published prerelease (last updated 2026-09-29 in the gallery profile). The published package page reports .NET 8 compatibility. Current development targets .NET 10 only; do not infer that the published package and current development have the same target frameworks or API surface.

The repository contains release-named commit [`3a0bcc6f7b6c010d1e9598bd09f17ffd6c4e02de`](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/3a0bcc6f7b6c010d1e9598bd09f17ffd6c4e02de), titled `release: ProtocolAI 0.1.0-alpha.2 with controlled publication`. Its presence in branch history is not sufficient proof that the exact published `.nupkg` was built from that SHA. The package's source SHA and artifact digest remain unverified from the evidence inspected for this audit. Recover them from authoritative publication workflow/artifact provenance before making any stronger source-to-package claim.

The previous ledger's historical November snapshot is superseded by this audit. Its old branch tips, ancestry counts, and candidate CI runs must not be presented as current facts.

## Exact-head verification

The latest completed implementation/Pages checkpoint [61bf3bc40fa157b5900cd0c08471d3f776fa793f](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/61bf3bc40fa157b5900cd0c08471d3f776fa793f) passed [Build/Test/Package #870](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/50421298477), [Sith Policy #527](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/50421298431), and [Pages #69](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/50421298798). The latest documentation-only checkpoint `684bcb3` has Build/Test/Package #876 and Sith #533 pending.

The library source/runtime checkpoint remains [5ec1c15](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/5ec1c15ba0f12e2e41394b5c753b2a6eaf05bb39); subsequent changes in this workstream are Observatory site/controller, Pages workflow, and documentation changes, not library wire-contract changes. The latest follow-on documentation commits are running their own exact-head checks; this ledger edit is not yet validated. The `publish_nuget` job was skipped. Cross-repository EventEnvelope conformance and human device acceptance remain open.

The package workflow's successful result is CI evidence only. NuGet publication remains owner-controlled and is not implied. Re-run the live Sith gate against any future governed release candidate.
## Pages and StoryBuilder coordination

ProtocolAi's specialist destination is the [Identity & Event Observatory](https://trentbest.github.io/TheSingularityWorkshop.ProtocolAi/), a first-person WebGL warehouse teaching six actual contract concerns: Define, Address, Preserve, Reject, Correlate, and Handoff. Its C# exhibits and links are pedagogical/source-linked evidence, not browser-executed .NET, live registry state, event telemetry, or an operational event broker.

The latest public Pages deployment is source [61bf3bc40fa157b5900cd0c08471d3f776fa793f](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/61bf3bc40fa157b5900cd0c08471d3f776fa793f), deployed successfully by [Pages run #69](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/50421298798). Both verification and deployment jobs succeeded. The deployed artifact is `17281847858`, SHA-256 `b6542205aa1099acf929c224fb045b33adc0ad347f705d4fb973c81ee34dfee0`. It includes full-range yaw, bounded vertical look, heading-relative movement, touch drag look, seven touch controls, camera-aligned station proximity, and a connected Event Exchange Chamber. Independent human desktop/mobile visual acceptance remains outstanding.

StoryBuilder's shared-universe coordination is tracked in [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21). ProtocolAi supplies technical truth and its specialist destination; StoryBuilder owns shared narrative canon/continuity; CiAi owns governed Pages deployment. The ProtocolAi handoff requests canonical destination/route/scene/beat assignments; the inspected thread has no StoryBuilder-authored assignment yet. ProtocolAi must consume StoryBuilder's canonical IDs rather than mint a parallel narrative model.
## Event interoperability and ownership

ProtocolAi owns application-defined vocabulary identities and the typed, versioned EventEnvelope v1 contract. It does not own producer authentication, evidence verification, durable inbox/outbox storage, transport delivery/retries, deduplication, replay, authorization, policy, or workflow execution.

The remaining host-side interoperability work is tracked in [ProtocolAi #13](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/issues/13) and [CROSS_REPOSITORY_EVENT_CONFORMANCE.md](CROSS_REPOSITORY_EVENT_CONFORMANCE.md). ProtocolAi may provide shared fixtures and contract guidance; implementation and operational proof belong to the consuming hosts and their domain owners.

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
