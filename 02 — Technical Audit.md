## Audit update — 2026-12-28
- PR #3 was reviewed and squash-merged as `62b490c9b96291992f92147c2adcdb8fdc593cce`.
- PR-head CI run #22 passed with 76 assertions. Main-branch run #23 for the merge commit was queued at the time of this audit; post-merge CI is pending.
- Important scope finding: current fixture helpers (`EscapeUweMeta`, `PrimaryTruncationReason`, and sample-array counter calculations) are test-local demonstrations. They are not shared production protocol code and do not establish end-to-end conformance. Treat the pass as repository self-test validation only.
- No Raft API compatibility claims changed. RML 2.8.15 is not locally validated; only historical v0.1.1 runtime evidence on RML 2.8.10 / Raft 1.1.01 remains.

## 2026-12-21 — follow-up CI verified
- Workflow run `50861968889` for corrected fixture commit `e6e270e5e66abb112a079c87e45b38cfc06c78fb` completed successfully.
- Job log reports `PASS: 76 assertions` on .NET SDK 8.0.428.
- Scope remains repository-only: catalog/world-planning self-tests and isolated G0 fixture assertions. No RML project build, UWE-META writer/parser integration, Raft runtime or Landmark registration was tested.
## 2026-12-21 — CI failure diagnosis and fixture correction
- Inspected PR #3 head and downloaded the exact failing GitHub Actions job log (run `49344312892`, job `151847824079`).
- Failure was deterministic and isolated: the top-N fixture's expected order was wrong. The canonical key sorts by scope first; both `scope-a` entries precede `scope-b`, so the retained parents are `parent-1` and `parent-9`.
- Corrected only the assertion expectation in `Program.cs`, commit `e6e270e5e66abb112a079c87e45b38cfc06c78fb`.
- No production code, Raft API assumptions, package, save or runtime state changed. Follow-up CI is pending verification.
## Automation run update — 2026-12-14
- Extended the isolated G0 fixture layer with deterministic UWE-META escaping, committed-stream counter accounting, and explicit truncation precedence checks.
- Commit: `afc400da535e31e1e35cb490e7fa59a9b4b8b682`.
- No local compiler, Windows device, Obsidian vault, Raft installation, or runtime state was accessed.
- Fresh CI result is pending; fixture execution is not yet claimed as passed.
- Current public RaftModLoader index lists RML 2.8.15 for Raft Update 1.1 (release 2026-12-13). This updates the research baseline only; compatibility with this project has not been tested.

# Authoritative repository-only status — 2026-11-16

This block supersedes conflicting older status paragraphs below. Historical build and installation reports are not fresh verification.

- v0.1.1: read-only runtime probe confirmed by user-provided F10 output on Raft 1.1.01 / Steam 22312909 / RML 2.8.10.
- v0.1.2: source is in GitHub; strict compile/package and file staging were reported historically, but were not re-run or rechecked in this run.
- v0.1.2 in-game load and probe: not confirmed.
- v0.1.3: not implemented; metadata-only design scope only.
- G0.3.2: seven diagnostic overflow/determinism findings reviewed.
- G0.3.3: proposed reconciliation documents the schema-backed ERROR key, duplicate multiset behavior, independent overflow flags, two-phase collection/serialization, reserve accounting, truncation precedence, committed-stream counters and writer-failure semantics. It is not normative and does not approve G0.
- Formal G0 approval: pending exact target-build metadata/IL and executable fixture evidence.
- Custom Landmark registration, AssetBundle integration, placement, persistence and multiplayer: unproven/not implemented.
- The latest main CI run `42664948843` passed `data-generation-tests` with 69 assertions on .NET SDK 8.0.427. This is data-only validation, not an RML build or game test.
- No Desktop Commander device or local Obsidian vault was accessible. This run used the GitHub repository and its mirrored Markdown project notes only.
- No local build, installation, package hash verification, game process, save or runtime state was accessed or changed.

See `01 — Roadmap.md` for the current project status and the v0.1.3 research notes for the design gates.

---

---
## Current verified project state — 2026-11-06 reconciliation
The diagnostic source-based mod was loaded by RML 2.8.10 on Raft 1.1.01 / Steam build 22312909. User screenshots confirmed the mod's Start log, World loaded log, and World save event log on a subsequent save. This verifies only the diagnostic lifecycle callbacks for this configuration.

A separate read-only World probe source was then prepared, preflight-compiled successfully with /warnaserror against AssemblyLoader, UnityEngine.CoreModule and Assembly-CSharp, and packaged into a local .rmod. Package SHA-256: AD3D2F4870C345F44DC2CF32868A302729A5C321492E25514D95C680C81EA575; size 31,937 bytes. The archive contains banner.jpg, icon.png, modinfo.json and RaftUltimateWorldExpansion.cs; packaged source matches the current project source. This updated package has NOT been installed or runtime-tested.

The current installed package in Raft/mods is still the earlier lifecycle-only build. The new probe only reads existing managers/fields and must be runtime-validated before it is used as evidence about live chunk/landmark counts.


## Runtime confirmation addendum — 2026-11-06
The in-game F10 screenshot from the user confirms that the v0.1.1 read-only World probe ran to completion.

Observed values:
- ChunkManager.allChunkSpawners: count 17 (List<ObjectSpawner_Chunk>)
- ChunkManager.chunks: count 9 (Chunk[])
- ChunkManager.chunkPoints: count 3 (Dictionary<ChunkPointType, List<ChunkPoint>>)
- ChunkManager.ChunkSize: 1000
- SceneLoader.loadedLandmarks: count 38 (List<SceneLoader+LandmarkData>)
- AssetBundleManager and AssetBundleHooker types were found, but Resources-based scene lookup returned 0 loaded objects / 0 scene instances for each.

Interpretation limits:
- chunkPoints count=3 is the dictionary entry count, not the total number of ChunkPoint instances across its lists.
- allChunkSpawners count=17 is the list length, not proof that all 17 are active or used in the current world.
- loadedLandmarks count=38 confirms loaded landmark metadata entries, not 38 spawned landmarks in the current world.
- Zero active-scene component instances for the two AssetBundle types does not prove they are unused; they may be static managers, non-Component classes, inactive/persistent objects, or accessed through another owner.
- No custom ChunkPointType, AssetBundle registration, save migration, or multiplayer authority was tested.


## Runtime confirmation — 2026-11-06
User-provided F10 output confirms v0.1.1 probe completion. Observed: ChunkManager.allChunkSpawners=17 (List<ObjectSpawner_Chunk>), chunks=9 (Chunk[]), chunkPoints=3 (Dictionary<ChunkPointType,List<ChunkPoint>> keys), ChunkSize=1000; SceneLoader.loadedLandmarks=38 (metadata entries). AssetBundleManager and AssetBundleHooker types were found, but the probe reported 0 loaded objects and 0 active-scene instances for each.

Interpretation limits: dictionary count 3 is key count, not total ChunkPoint count; spawner count 17 is list length, not proof all are active; loadedLandmarks 38 is metadata count, not spawned Landmark count. No custom type registration, bundle registration, persistence, or multiplayer behavior was tested.


## v0.1.2 diagnostic extension — 2026-11-06
The second diagnostic pass extends v0.1.1 without changing the single RML entry point. It reads the ChunkManager.chunkPoints dictionary via IDictionary, enumerates bounded point lists, enumerates allChunkSpawners with a hard cap, and inspects bounded instance fields using reflection. It also records metadata-only field and method signatures for ChunkPoint, ObjectSpawner_Chunk, SO_ChunkSpawnRuleAsset, AssetBundleManager, AssetBundleHooker, and enum values for ChunkPointType.

Safety limits: max 8 dictionary keys; max 12 points per key; max 20 spawners; max 18 fields per object; max 24 type fields and 32 declared method signatures. No properties/getters or game methods are invoked. No spawn, bundle load, save mutation, or network method is called.

Build evidence: Core preflight compile passed with `/warnaserror` against the installed Raft/RML references. RML `.rmod` built, extracted successfully after copying to `.zip` for verification, package metadata reports version 0.1.2, and packaged C# source SHA-256 matches the project source (`3784A29AF9DD8B375045822933C82E9F58B283133F5652EF2A028244D4FBBF52`). Package SHA-256: `A3EC96A043CC1F8DFB73C7BD02742EBE7522955A5005C636F9BB1AA52996577A`.

Runtime status: NOT TESTED. Raft.exe was still running at the time of packaging, so the installed `Raft\mods\RaftUltimateWorldExpansion.rmod` was deliberately not replaced. Candidate is stored in `05 — Releases/v0.1.2-world-probe-candidate`.


## v0.1.2 final rebuild correction — 2026-11-06
The final candidate was rebuilt after enabling bounded field inspection for each spawner entry (the first draft enumerated spawner types only). Final strict Core preflight compile passed. Final extracted package reports version 0.1.2 and source integrity matches the project source. Final source SHA-256: `383255F3EA7D814DE9AB07A99D15411B6C6D89F5E89645D162A13D0691065025`. Final package SHA-256: `03283EAAF08126C1B1AF11DCD85A49BCE80A996EA19F9F026E6965CD81CB11C2`. These hashes supersede the earlier first-draft hashes in this document. Runtime test is still pending; installed package remains untouched because Raft.exe is running.


## v0.1.2 installation staging — 2026-11-06
- User confirmed Raft was closed; process inventory contained no `Raft.exe` process.
- Installed mod backup created at `05 — Releases/backup-installed-before-v0.1.2-20261106/RaftUltimateWorldExpansion-installed-before-v0.1.2.rmod`.
- Previous installed package SHA-256: `AD3D2F4870C345F44DC2CF32868A302729A5C321492E25514D95C680C81EA575`.
- Candidate copied to `C:\Program Files (x86)\Steam\steamapps\common\Raft\mods\RaftUltimateWorldExpansion.rmod`.
- Installed package SHA-256 verified as `03283EAAF08126C1B1AF11DCD85A49BCE80A996EA19F9F026E6965CD81CB11C2`, exactly matching v0.1.2 candidate.
- This verifies file staging only. RML loading and the v0.1.2 in-game probe are still pending until the user launches Raft and loads a test world.


## Current state correction — after v0.1.2 staging
The later installation record supersedes older paragraphs in this file that say the installed package is still the lifecycle-only build or that Raft.exe was running during staging. The user closed Raft; the prior installed package was backed up; v0.1.2 was copied into the Raft mods directory and its SHA-256 matched the verified candidate. Current truth: v0.1.2 is staged/installed at file level; no v0.1.2 in-game load has yet been observed. User requested continuation without launching the game, so current work remains static/offline research and code review.

[executed on device: DESKTOP-3MKBODB (8088b63f-2a05-4f71-a7a4-ad740486ff11)]

## Repository-only status reconciliation — 2026-11-06

This section supersedes contradictory earlier status paragraphs in this file:

- **v0.1.1:** the first read-only World probe was runtime-confirmed by the user's F10 screenshot. Its observed counts are documented above and are limited to the tested Raft 1.1.01 / Steam build 22312909 / RML 2.8.10 setup.
- **v0.1.2:** the final candidate source/package was built and hash-verified on the user's Windows machine, and the candidate was staged into the local Raft mods directory after backing up the prior package. This repository-only session did not inspect that machine, re-verify the installed file, compile, or launch Raft. Therefore the repository records the prior staging report as historical evidence, but **v0.1.2 runtime validation remains pending**.
- The repository contains the selected source and documentation, not the local game assemblies, full Unity project, generated metadata dump, or packaged release artifacts. Static IL/ownership analysis cannot be completed from this repository alone.
- The portable MSBuild path changes were reviewed as text in the committed project file. They have not been compiled on a second machine in this workflow.
- Custom AssetBundle registration, custom Landmark registration, custom ChunkPointType support, persistence, and multiplayer remain unproven.

**Operating boundary:** current work is GitHub-repository-only. Do not claim fresh local build, installation, package hash verification, or runtime testing unless new evidence is supplied.


## API and toolchain source check — 2026-11-09

### Confirmed from official/public primary sources
- The [RaftModLoader download page](https://www.raftmodding.com/Download) lists launcher **2.8.10** for **Raft Update 1.1** and states that the loader supports the official Steam release on Windows 10. This confirms the published loader/update pairing, not the current state of the user's local installation.
- The [Raft Mod API Mod class reference](https://api.raftmodding.com/modding-api/mod) documents lifecycle callbacks including `WorldEvent_WorldLoaded` and `WorldEvent_WorldSaved`, plus `GetEmbeddedFileBytes`. The page is marked as last updated two years ago; it is useful API surface documentation, not proof of exact current-build registration semantics or call order.
- The [mod-project tutorial](https://api.raftmodding.com/modding-tutorials/how-to-create-a-mod-project) specifies Unity 2019.3.5f1 for its documented project workflow. Because the tutorial is old, this value must not be treated as verified evidence of the installed game's runtime Unity version or as proof that a current AssetBundle pipeline is compatible.
- The [Harmony basics guide](https://api.raftmodding.com/modding-tutorials/harmony-basics) demonstrates method patching. It does not identify a safe custom Landmark registration target; no Harmony patch is approved by this audit.
- The [Raft modding guidelines](https://www.raft-game.com/modding-guidelines.html) require permission before incorporating third-party work and prohibit sharing the game itself. New assets must be original or appropriately licensed.

### Audit disposition
The public documentation supports continuing with the existing RML mod project and lifecycle/read-only diagnostic path. It does **not** prove custom Landmark registration, custom ChunkPointType extension, custom AssetBundle registration, safe placement, save migration, or host-authoritative multiplayer. The project must continue to treat those paths as blocked pending exact target-build metadata and IL/call-site evidence.

The repository's data-only world-generation self-test workflow passed on both PR #1 runs; the latest is run 42664628650: 69 assertions under .NET SDK 8.0.427. This does not validate the RML entry point, Unity/Raft runtime APIs, AssetBundles, or live world integration.

The v0.1.3 G0.3.1 review is a documentation correction only. No RML API call, Harmony patch, AssetBundle operation, game mutation, C# source change, build, package, installation, or runtime test was performed.

## New repository-only evidence — 2026-12-07
A small executable fixture layer was added to the existing data-only self-test program. It checks three G0 design invariants without referencing Raft assemblies: canonical top-N retention is independent of encounter order, duplicate ERROR descriptors remain valid as a bounded multiset, and the SUMMARY reserve calculation reaches a fixed point. This is executable fixture evidence for the isolated algorithms only; it is not evidence of UWE-META/1 wire compatibility, RML loading, or game runtime behavior.

Commit: `dd46ca2f3cff55c4cd1fea6339cdefec24b9f1a9`.

No local compiler, Windows device, Obsidian vault, or Raft installation was accessed in this run. Fresh CI for this commit had not returned at report time.
