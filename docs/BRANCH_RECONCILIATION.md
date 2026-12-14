<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" />
  </a>
</p>

# Branch Reconciliation Ledger

**Review date:** 2026-12-14 UTC  
**Audited development head:** [`b4f4f592cbe447cec07305a2c001bb7ddb413bf1`](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/b4f4f592cbe447cec07305a2c001bb7ddb413bf1)  
**Live master head:** [`096393ef0aca574c653a152951925debb96acc55`](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/096393ef0aca574c653a152951925debb96acc55)  
**Branch inventory:** exactly `development` and `master`; no noncanonical branch exists.  
**Open pull requests:** none.  
**Compare:** `development` is 726 commits ahead and 48 behind `master` (`master...development`, GitHub compare API, 2026-12-14; refreshed after the audit/documentation commits).  
**Disposition:** preserve both branches. No merge, reset, force-push, branch deletion, release, Pages deployment, or package publication was performed for this audit.

## Current branch inventory

| Branch | Live tip at audit | Meaning | Disposition |
|---|---|---|---|
| `development` | `b4f4f592cbe447cec07305a2c001bb7ddb413bf1` | Active implementation, documentation, tests, and next candidate | Preserve; continue work here |
| `master` | `096393ef0aca574c653a152951925debb96acc55` | Published-package history / release baseline | Preserve; do not move to current development |

The permanent Sith target remains exactly these two refs. The current inventory was fetched from GitHub's branches endpoint. The last completed exact-head Sith check is [#49226944887](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49226944887) on `c3fdc6a`; the current audit-only tip `b4f4f59` has new exact-head checks queued and is not yet claimed verified.

The histories are intentionally diverged. Do not merge, reset, force-push, or rewrite `master` to make the graph appear simpler. The ahead/behind counts describe Git ancestry, not work quality, package provenance, or a recommendation to reconcile the histories.

## Published package and source provenance

The [NuGet Gallery](https://www.nuget.org/packages/TheSingularityWorkshop.ProtocolAi) currently lists `0.1.0-alpha.2` as the latest published prerelease (last updated 2026-09-29 in the gallery profile). The published package page reports .NET 8 compatibility. Current development targets .NET 10 only; do not infer that the published package and current development have the same target frameworks or API surface.

The repository contains release-named commit [`3a0bcc6f7b6c010d1e9598bd09f17ffd6c4e02de`](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/3a0bcc6f7b6c010d1e9598bd09f17ffd6c4e02de), titled `release: ProtocolAI 0.1.0-alpha.2 with controlled publication`. Its presence in branch history is not sufficient proof that the exact published `.nupkg` was built from that SHA. The package's source SHA and artifact digest remain unverified from the evidence inspected for this audit. Recover them from authoritative publication workflow/artifact provenance before making any stronger source-to-package claim.

The previous ledger's historical November snapshot is superseded by this audit. Its old branch tips, ancestry counts, and candidate CI runs must not be presented as current facts.

## Exact-head verification

The latest fully verified development/documentation head before the current audit-only refresh, [`c3fdc6ae6ef5c5c342f9d8c359fbcf9c0f110259`](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/c3fdc6ae6ef5c5c342f9d8c359fbcf9c0f110259), passed:

- [Build, test, and package workflow #49226944931](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49226944931): restore, Release build, .NET 10 solution tests with coverage, Codecov upload, pack, packaged-documentation checks, API-guide checks, and clean-consumer install/build all succeeded.
- [Sith policy workflow #49226944887](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49226944887): permanent branch-policy evaluation succeeded.

The follow-up documentation-only commit [`b4f4f592cbe447cec07305a2c001bb7ddb413bf1`](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/b4f4f592cbe447cec07305a2c001bb7ddb413bf1) refreshes the branch compare and audit status; its exact-head build/test/package and Sith checks are queued, so it is not yet certified.

The `publish_nuget` job was skipped. A successful pack is a CI artifact, not a publication. NuGet publication remains disabled/owner-controlled and requires explicit authorization for the specific package/version.

The live Sith gate is time-bound. Re-run it against the exact candidate before any future governed release operation; this ledger is not a substitute for live verification.

## Pages and StoryBuilder coordination

ProtocolAi's specialist destination is the [Identity & Event Observatory](https://trentbest.github.io/TheSingularityWorkshop.ProtocolAi/), a first-person WebGL warehouse teaching six actual contract concerns: Define, Address, Preserve, Reject, Correlate, and Handoff. Its C# exhibits and links are pedagogical/source-linked evidence, not browser-executed .NET, live registry state, event telemetry, or an operational event broker.

The latest Pages source recorded by the domain audit is [`e58550944230b6232d9ba511a8dbe7c72611c605`](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/commit/e58550944230b6232d9ba511a8dbe7c72611c605), deployed by [Pages run #49193625686](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/actions/runs/49193625686). The subsequent `ProtocolValue` default-state correction and this ledger refresh do not themselves establish a new Pages deployment. No human desktop/mobile visual acceptance is claimed.

StoryBuilder's shared-universe coordination is tracked in [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21). ProtocolAi supplies technical truth and its specialist destination; StoryBuilder owns shared narrative canon/continuity; CiAi owns governed Pages deployment. StoryBuilder's own branch-policy blocker remains separate and must not be bypassed by this repository.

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
