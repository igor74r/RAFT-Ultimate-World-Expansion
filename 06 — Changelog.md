## 2026-12-28 — PR #3 merged and evidence boundary clarified
- Reviewed and squash-merged PR #3 into `main`; merge commit: `62b490c9b96291992f92147c2adcdb8fdc593cce`.
- PR-head CI run #22 passed with 76 assertions. Post-merge main run #23 was queued at the time of this update.
- Clarified that G0 fixtures are test-local demonstrations, not a production UWE-META implementation or full conformance suite.
- No game files, local installation, saves, or runtime state changed.

## 2026-12-21 — corrected G0 fixture CI pass
- Fixed canonical top-N expected ordering after run `49344312892` failed.
- Follow-up run `50861968889` passed with `PASS: 76 assertions` on .NET SDK 8.0.428.
- PR #3 remains open; this is a repository-only data/self-test pass, not an RML or Raft runtime test.
## 2026-12-21 — fix G0 fixture expectation after CI failure
- Inspected PR #3 CI run `49344312892`; diagnosed the top-N assertion's expected value as inconsistent with the implemented canonical sort order.
- Corrected the expected retained second parent from `parent-2` to `parent-9` in `tests/WorldGeneration.SelfTests/Program.cs`.
- Commit: `e6e270e5e66abb112a079c87e45b38cfc06c78fb`.
- Follow-up CI not yet verified. No production/game code changed.
## 2026-12-14 — G0 fixture extension and API baseline refresh

- Extended `tests/WorldGeneration.SelfTests/Program.cs` with executable checks for UWE-META escaping, committed-stream counters, and truncation-reason precedence.
- Kept the checks repository-only and independent of Raft runtime assemblies.
- Commit: `afc400da535e31e1e35cb490e7fa59a9b4b8b682`.
- Refreshed the external research note: RaftModLoader public sources list RML 2.8.15 for Raft Update 1.1, released 2026-12-13. This is not local compatibility evidence.
- Fresh CI pending at report time.


### Read-only World probe source and package — 2026-11-06
- Created documentation/project backup at 05 — Releases/backup-docs-20261106-worldgen-audit and backup-rml-project-20261106-pre-worldprobe before edits.
- Added a read-only world-manager inspection path to the current project source (manager discovery and field/count inspection only; no world mutation).
- Preflight compile passed with framework csc.exe /warnaserror and local AssemblyLoader, UnityEngine.CoreModule and Assembly-CSharp references; output 6,144 bytes.
- Rebuilt local source-based .rmod. Size 31,937 bytes; SHA-256 AD3D2F4870C345F44DC2CF32868A302729A5C321492E25514D95C680C81EA575.
- Verified ZIP root entries and confirmed packaged source matches current project source.
- The updated package was NOT copied to Raft/mods and has NOT been tested in-game. Existing installed lifecycle-only package remains untouched.


## v0.1.1 runtime World probe confirmed — 2026-11-06
### Confirmed
- User activated the mod in RML; Mod Manager status changed from NOT LOADED to RUNNING.
- In-game F10 output confirmed World probe completion.
- Runtime counts: ChunkManager allChunkSpawners=17, chunks=9, chunkPoints dictionary count=3, ChunkSize=1000; SceneLoader.loadedLandmarks=38.
- AssetBundleManager and AssetBundleHooker types were found, with zero active-scene component instances reported.
- Probe completion explicitly confirmed that no chunk points, landmarks, bundles or save data were changed.

### Next
- Add a bounded, read-only second-level inspection of ChunkPoint dictionary keys and spawner entries.
- Investigate AssetBundle manager ownership and registration API without loading or mutating bundles.


## v0.1.1 runtime World probe confirmed — 2026-11-06
- User activated the mod in RML; status changed from NOT LOADED to RUNNING.
- F10 output confirmed successful read-only probe completion.
- Observed counts: 17 spawners, 9 chunks, 3 ChunkPoint dictionary keys, ChunkSize 1000, and 38 loaded Landmark metadata entries.
- AssetBundleManager and AssetBundleHooker types were found; no active-scene component instances were reported.
- Next: bounded read-only inspection of ChunkPoint keys/spawners and AssetBundle manager ownership.


## v0.1.2 — bounded world diagnostics candidate — 2026-11-06
- Added bounded enumeration of ChunkManager.chunkPoints dictionary keys and contained ChunkPoint records.
- Added bounded enumeration and field inspection of allChunkSpawners.
- Added metadata-only field/method surface inspection for ChunkPoint, ObjectSpawner_Chunk, SO_ChunkSpawnRuleAsset, AssetBundleManager, AssetBundleHooker and ChunkPointType.
- Added hard output caps to avoid unbounded log spam.
- Preserved read-only behavior and single-entry-point architecture.
- Core preflight compile and RML package integrity validation passed.
- In-game validation remains pending; installed package was intentionally not replaced while Raft.exe was running.


## v0.1.2 final rebuild correction — 2026-11-06
The final candidate was rebuilt after enabling bounded field inspection for each spawner entry (the first draft enumerated spawner types only). Final strict Core preflight compile passed. Final extracted package reports version 0.1.2 and source integrity matches the project source. Final source SHA-256: `383255F3EA7D814DE9AB07A99D15411B6C6D89F5E89645D162A13D0691065025`. Final package SHA-256: `03283EAAF08126C1B1AF11DCD85A49BCE80A996EA19F9F026E6965CD81CB11C2`. These hashes supersede the earlier first-draft hashes in this document. Runtime test is still pending; installed package remains untouched because Raft.exe is running.


## v0.1.2 installation staging — 2026-11-06
- User confirmed Raft was closed; process inventory contained no `Raft.exe` process.
- Installed mod backup created at `05 — Releases/backup-installed-before-v0.1.2-20261106/RaftUltimateWorldExpansion-installed-before-v0.1.2.rmod`.
- Previous installed package SHA-256: `AD3D2F4870C345F44DC2CF32868A302729A5C321492E25514D95C680C81EA575`.
- Candidate copied to `C:\Program Files (x86)\Steam\steamapps\common\Raft\mods\RaftUltimateWorldExpansion.rmod`.
- Installed package SHA-256 verified as `03283EAAF08126C1B1AF11DCD85A49BCE80A996EA19F9F026E6965CD81CB11C2`, exactly matching v0.1.2 candidate.
- This verifies file staging only. RML loading and the v0.1.2 in-game probe are still pending until the user launches Raft and loads a test world.

[executed on device: DESKTOP-3MKBODB (8088b63f-2a05-4f71-a7a4-ad740486ff11)]

## Repository-only research continuation — 2026-11-06

- Added `01 — Research/AssetBundle and Landmark Integration Plan.md`.
- Documented the known static API surface for SceneLoader, Landmark, AssetBundleManager, AssetBundleHooker and `GetEmbeddedFileBytes(String)`.
- Added evidence gates for metadata/IL, offline asset validation, controlled runtime, save/reload and multiplayer.
- Linked the new plan from README.
- Reviewed portable MSBuild property definitions and HintPath usage in the repository; no compilation was performed.
- No game files, local project files, saves, or runtime state were accessed or changed.


## Evidence/status reconciliation — 2026-11-06

- Corrected Technical Audit and Modules status descriptions to distinguish v0.1.1 runtime evidence from v0.1.2 historical build/staging evidence.
- Added an explicit repository-only evidence boundary: no fresh local verification, compilation, or game launch occurred.
- Clarified that custom Landmark/AssetBundle registration, custom chunk types, persistence and multiplayer remain unproven.


## First Landmark prototype specification — 2026-11-06

- Added `01 — Research/First Landmark Prototype Specification.md`.
- Defined the first isolated Landmark's provisional identity, minimal original scene scope, logical responsibilities, lifecycle proof obligations, safety rules and P0–P6 acceptance gates.
- Linked the specification from README and Architecture.
- No C# implementation, asset bundle, game file, save, or runtime state was changed.


## Landmark API evidence matrix — 2026-11-06

- Added `01 — Research/Landmark API Evidence Matrix.md` with recorded member observations, runtime/static evidence boundaries, missing proof and an IL capture template.
- Linked the matrix from README, Roadmap and Architecture.
- No game API calls, C# implementation, local build, game launch, or save modification occurred.


## v0.1.2 diagnostic source review — 2026-11-06

- Added `01 — Research/v0.1.2 Diagnostic Source Review.md`.
- Audited the checked-in diagnostic source for coverage limits and defined a safe metadata-only v0.1.3 research scope.
- No code, package version, local build, game process, save or runtime state was changed.


## Repository status and README correction — 2026-11-06

- Added an authoritative status block to Roadmap to supersede conflicting historical checklist entries.
- Corrected README's current status to distinguish v0.1.1 runtime confirmation from v0.1.2 historical build/staging reports and unconfirmed in-game validation.
- Repaired README research links and added the missing prototype specification link.
- Added the same evidence boundary to Technical Audit.
- No code, package, local installation, game process, or save was changed.


## v0.1.3 metadata probe design — 2026-11-06

- Added 01 — Research/v0.1.3 Metadata Probe Implementation Plan.md.
- Specified metadata-only type/member inventory, deterministic output, bounded limits, duplicate handling, truncation and exception isolation.
- Added source safety checklist, acceptance tests M01–M12, and release gates G0–G5.
- Linked the plan from README, Roadmap and Landmark API Evidence Matrix.
- Design only: no C# source, package, local installation, game process, save or runtime state was changed.


## v0.1.2 diagnostic boundedness audit — 2026-11-06

- Added `01 — Research/v0.1.2 Diagnostic Boundedness Audit.md` after static review of the checked-in RML source.
- Identified full-array materialization before output caps, missing global output budget, first-match type lookup, runtime-value output and early completion-latch risks.
- Recorded v0.1.3 design corrections and regression cases B-T01–B-T10.
- No C# source, package, local installation, game process, or save was changed.


## v0.1.3 resource budget refinement — 2026-11-06

- Refined the metadata-only probe plan with provisional global/per-type budgets, a versioned line-oriented output contract, and explicit Reflection allocation/time-bound caveats.
- Added regression requirements RB01–RB15 for global caps, escaping, deterministic output, error handling and honest completion status.
- Design only: no C# source, package, local installation, game process, save or runtime state was changed.


## v0.1.3 build-compatibility constraints — 2026-11-06

- Recorded repository project settings: legacy MSBuild ToolsVersion 15.0, .NET Framework target v4.8, C# language version 7.3, library output and deterministic compilation.
- Clarified that project target framework does not prove the game's actual runtime or compiler version.
- Added source-compatibility guardrails for the planned metadata probe; no project format, dependency, C# source or package was changed.


## v0.1.3 Type Discovery and Reflection Safety Specification — 2026-11-06

- Added `01 — Research/v0.1.3 Type Discovery and Reflection Safety Specification.md`.
- Defined the nine-type allowlist, short-name versus exact-FullName matching, duplicate/ambiguity rules, loaded-assembly-only discovery, and safe handling of `ReflectionTypeLoadException` and null type slots.
- Specified deterministic type/member identity, metadata-only inventory, explicit side-effect prohibitions, bounded failure isolation, terminal status semantics, and acceptance tests TD01–TD20.
- Linked the specification from README and Roadmap.
- Design/documentation only: no C# source, build, package, local installation, game process, save, or runtime state was changed.


## v0.1.3 G0 cross-review clarifications — 2026-11-06

- Cross-reviewed the metadata probe plan, reflection safety specification, boundedness audit, resource budgets and C# 7.3/.NET Framework 4.8 project constraints.
- Clarified bounded complete candidate counting versus the eight-identity output cap; no resolution after truncation.
- Prevented duplicate accessor METHOD records and double-counting of property/event members.
- Prevented enum constants from being duplicated as FIELD records or counted against the shared member budget.
- Added regression cases TD21–TD25 and recorded G0 as REVIEWED — APPROVAL PENDING, not approved.
- Documentation only; no C# source, build, package, local installation, game process, save or runtime state was changed.


## v0.1.3 UWE-META/1 output schema — 2026-11-06

- Added `01 — Research/v0.1.3 UWE-META-1 Output Schema.md` as the normative protocol specification.
- Defined framing, UTF-8/LF encoding, escaping, null/unknown sentinels, positional layouts for RUN/ASSEMBLY/TYPE/FIELD/PROPERTY/EVENT/METHOD/CTOR/ENUM/ERROR/TRUNCATED/SUMMARY, deterministic ordering, parser checks and terminal status rules.
- Added schema acceptance tests OS01–OS15 and resolved five schema design decisions in the normative schema section. Formal G0 approval remains pending; exact target-build metadata/IL is absent and TD01–TD25 / OS01–OS15 have not been executed.
- Documentation only; no C# source, parser/writer, build, package, local installation, game process, save or runtime state was changed.

## v0.1.3 G0.3 consistency repairs — 2026-11-06

- Normalized UWE-META/1 character accounting: both logical unescaped and final escaped serialized UTF-16 payload ceilings apply.
- Made diagnostic ordering deterministic and independent of encounter sequence.
- Clarified global 512-record accounting, including RUN, ERROR, TRUNCATED and SUMMARY, plus the additional 32-ERROR ceiling.
- Corrected OS03 backslash wording and OS09 serialized UTF-16 character-limit wording.
- Aligned the Reflection Safety Specification and Metadata Probe Implementation Plan with bounded top-eight candidate retention and the common output budgets.
- Updated Roadmap and Changelog to show the five schema design decisions resolved while formal G0 approval remains pending.
- Re-fetched and verified all five changed documents. Documentation only; no C# implementation, fixture execution, build, package, installation or game runtime activity occurred.


## G0.3.1 output-budget protocol cross-review — 2026-11-09

- Cross-reviewed the terminal reserve against the UWE-META/1 512-record and 48,000 UTF-16-code-unit ceilings.
- Specified fixed-point calculation for `SUMMARY.characters_emitted`, because the field counts the SUMMARY record that contains the field.
- Replaced encounter-order ERROR buffering with deterministic bounded top-32 retention; ERROR.sequence is assigned after sorting.
- Added design acceptance cases BR11–BR12, OS16–OS17 and M13–M14 across the protocol, schema, plan and reflection-safety notes.
- Checked current public RaftModLoader documentation: launcher 2.8.10 is listed for Raft Update 1.1; lifecycle callbacks and embedded-file access are documented, but custom Landmark/AssetBundle registration remains unproven.
- Updated README, Roadmap, Technical Audit, Testing and Known Issues.

Documentation/design only. No C# source, build, package, installation, local Obsidian vault, game process, save or runtime state was changed.

## World-generation CI verification — 2026-11-09

- PR #1 triggered workflow run `42664478361`.
- Job `data-generation-tests` completed successfully on .NET SDK 8.0.427.
- Job log reports `PASS: 69 assertions`.
- This verifies the content-only catalog/biome/region/spawn planning self-tests; it does not validate RML loading or live Raft integration.
- A Node.js 20 deprecation warning was emitted by the GitHub Actions runtime; no test failure resulted.

## Latest PR-head CI rerun — 2026-11-09

- Workflow run `42664628650` (run number 5) completed with conclusion `success`.
- `data-generation-tests` reports `PASS: 69 assertions` on .NET SDK 8.0.427.
- This run validates the final documentation PR head's existing data-only world-generation tests; it does not execute UWE-META/1 design cases or load the mod in Raft.

## G0.3.2 / G0.3.3 diagnostic protocol reconciliation — 2026-11-16

- Re-read the current repository status and all primary project notes; confirmed that PHASE 0 / G0 review remains unfinished and v0.1.3 has not been implemented.
- Cross-reviewed G0.3.2 against the actual UWE-META/1 ERROR/TRUNCATED/SUMMARY grammar and found that the audit's suggested `error_code` / occurrence-ordinal wording did not match the schema fields.
- Added G0.3.3 as a non-normative proposal: canonical ERROR key is `(scope, stable parent metadata identity, operation, exception_type, recoverable)`; identical descriptors are a bounded multiset and need no occurrence ordinal.
- Specified separate ERROR-cap overflow and output-cap omission flags, bounded collection/canonicalization/serialization phases, independent logical/escaped reserve charging, fixed primary truncation-reason precedence, committed-stream SUMMARY counters and writer-failure semantics.
- Added G033-T01–G033-T10 as design acceptance cases; none has been executed.
- Updated the Implementation Plan, Reflection Safety Specification, UWE-META/1 design note, Roadmap, Technical Audit, Testing, Known Issues and README. Added cross-references to the G0.3.2 audit and G0.3.1 proposal.
- Rechecked the latest main CI run `42664948843`: `data-generation-tests` passed 69 assertions on .NET SDK 8.0.427. This does not test the diagnostic protocol or RML mod.
- No RaftModLoader API changes were made, so no new API compatibility claim was introduced. The last official API-source audit remains the 2026-11-09 record.
- Documentation/design only. No C# source, build, package, local Obsidian vault, Desktop Commander device, game process, save, installed mod or runtime state was accessed or changed.

## 2026-12-07 — repository-only G0 fixture checks
- Added executable fixture checks to `tests/WorldGeneration.SelfTests/Program.cs`.
- Covered deterministic canonical top-N ERROR retention, encounter-order independence, duplicate descriptor handling and SUMMARY reserve fixed-point convergence.
- Kept the checks independent of Raft assemblies and runtime state.
- Commit: `dd46ca2f3cff55c4cd1fea6339cdefec24b9f1a9`.
- Fresh CI result was not yet available at report time; no runtime or local-device claim is made.
