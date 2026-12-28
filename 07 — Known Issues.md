## 2026-12-28 — status update
- PR #3 merged as `62b490c9b96291992f92147c2adcdb8fdc593cce`; PR-head CI passed (76 assertions), while post-merge main CI run #23 was still queued.
- **ISSUE-023 remains OPEN:** no production UWE-META writer/parser; current fixtures validate local helper examples only, not full protocol semantics or serialized output.
- **ISSUE-024 remains OPEN:** RML 2.8.15 public release note is a research baseline only; local compatibility is not verified. Historical runtime evidence is RML 2.8.10.
- **ISSUE-020 remains OPEN:** no connected Windows device, local Obsidian vault, Raft installation or exact target-build DLL/IL was available in this run.

## 2026-12-21 — ISSUE-025 resolved
- The incorrect expected top-N parent was corrected in commit `e6e270e5e66abb112a079c87e45b38cfc06c78fb`.
- Follow-up workflow run `50861968889` passed with 76 assertions. **Resolved for the current fixture implementation.**
- ISSUE-023 (full UWE-META conformance), ISSUE-024 (RML version drift) and ISSUE-020 (local validation environment unavailable) remain open.
## 2026-12-21 — ISSUE-025: G0 fixture expectation mismatch
- PR #3 CI run `49344312892` exposed a failing canonical top-N assertion. The fixture expected `parent-2`, although the declared sort order compares `scope` first and therefore selects `parent-1` and `parent-9` from `scope-a` before any `scope-b` item.
- Corrected the fixture expectation in commit `e6e270e5e66abb112a079c87e45b38cfc06c78fb`. Resolution remains **pending fresh CI**.
- This was a test expectation defect; it does not establish a defect in the production planner or UWE-META implementation.
## 2026-12-14 — fixture and loader-baseline update
- **ISSUE-023 — Full UWE-META conformance remains open:** escaping, committed-stream counters and truncation precedence now have isolated executable checks, but writer/parser integration, exact escaped-length accounting and terminal-status behavior remain unimplemented.
- **ISSUE-024 — Loader-version drift:** public RaftModding sources now list RML 2.8.15 for Raft Update 1.1 (released 2026-12-13), while this project has only historical runtime evidence for RML 2.8.10. A local compatibility check is required before changing the supported baseline.


## Current issue status reconciliation — 2026-11-06
This section supersedes stale statuses in the original table above.
- ISSUE-001: Partially resolved — launcher UI reports RML 2.8.10; only the tested configuration is confirmed.
- ISSUE-002: Open — legacy RML tutorial Unity editor version differs from installed Raft runtime; asset workflow not confirmed.
- ISSUE-003: Resolved for tested configuration only — lifecycle-only mod loaded on Raft build 22312909 / RML 2.8.10.
- ISSUE-004: Open — separate Raft_Ultimate_Survival prototype remains out of scope and unverified.
- ISSUE-005: Resolved — official Mod Creator project exists.
- ISSUE-006: Partially resolved — direct source compilation works with framework csc.exe; no .NET SDK/MSBuild project build established.
- ISSUE-007: Resolved — Launcher/Mod Creator available.
- ISSUE-008: Open — item/recipe/network API details remain unverified.
- ISSUE-009: Open — generated csproj reference paths remain unvalidated.
- ISSUE-010: Partially resolved — metadata accepted by RML; author remains blank for release.
- ISSUE-011: Resolved — diagnostic Core source integrated and loaded.
- ISSUE-012: Risk documented — build.bat is packaging-only and deletes same-name package; always preserve/verify old artifact first.
- ISSUE-013: Resolved for diagnostic lifecycle smoke test.
- ISSUE-014 through ISSUE-017: Open research blockers for custom AssetBundle registration, custom point types, persistence/network authority and Unity asset workflow.
- Updated read-only World probe package is built locally but not installed/runtime-tested; do not close this test item yet.


## Runtime probe reconciliation — 2026-11-06
- Supersedes earlier note that v0.1.1 was not runtime-tested: user-provided F10 output confirms the probe completed.
- Custom AssetBundle registration remains OPEN; type discovery is not proof of registration support.
- Custom ChunkPointType registration remains OPEN; vanilla enum appears closed in static audit.
- Persistence and multiplayer authority remain OPEN.
- Count caveats: dictionary count=3 means keys, not total points; spawner count=17 is list length; loadedLandmarks=38 is metadata, not spawned objects.


## v0.1.2 candidate limitations — 2026-11-06
- v0.1.2 has not yet been loaded in-game; do not treat its expected output as runtime evidence.
- Reflection enumeration depends on the runtime collections implementing non-generic IDictionary/IEnumerable; unsupported implementations will log a bounded diagnostic failure without mutation.
- Field inspection reports non-scalar object references by type only; it does not traverse arbitrary graphs.
- The probe does not invoke methods, so it cannot prove the actual behavior of AssetBundle registration or landmark initialization.
- The current installed package was not overwritten because Raft.exe was still present in the process list.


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


## Repository-only continuation — 2026-11-09

- **ISSUE-018 — SUMMARY self-accounting:** the schema counts the serialized SUMMARY payload in `characters_emitted`, which is self-referential. **Resolved at design level** with a bounded fixed-point calculation; writer/parser fixture coverage remains pending.
- **ISSUE-019 — ERROR cap determinism:** retaining the first 32 encountered diagnostics could make output depend on reflection enumeration order. **Resolved at design level** with deterministic top-32 retention and post-sort sequence assignment; fixture coverage remains pending.
- **ISSUE-020 — Local validation environment unavailable:** no Desktop Commander device is connected and the local Obsidian vault/game installation cannot be inspected in this run. **Open.** Required evidence is a connected authorized development device or a supplied exact target-build metadata/IL dump. Do not claim local compilation, installation, or runtime validation until then.

Existing custom Landmark, AssetBundle, custom ChunkPointType, persistence, multiplayer and asset-workflow blockers remain open.

## Repository-only continuation — 2026-11-16

- **ISSUE-021 — G0.3.2 diagnostic key/schema mismatch:** the audit wording suggested an error-code component and deterministic occurrence ordinal that are not fields in the UWE-META/1 ERROR record. **Resolved at proposal level** in G0.3.3 using the schema-backed canonical key `(scope, stable parent metadata identity, operation, exception_type, recoverable)` and bounded multiset handling for identical descriptors. No new schema field is introduced. Fixture verification remains pending.
- **G0.3.2 overflow/serialization findings:** separate ERROR-cap overflow from output-cap omission; specify two-phase bounded collection/serialization; independent logical/escaped reserve charging; deterministic primary truncation reason; committed-stream counters; and writer-failure handling. **Documented in G0.3.3; not implemented or tested.**
- **G033-T01–G033-T10:** design acceptance cases added; all remain NOT RUN because no writer/parser fixture harness exists and formal G0 approval is pending.
- **ISSUE-020 — Local validation environment unavailable:** still OPEN. Desktop Commander device discovery returned no connected devices on 2026-11-16; the local Obsidian vault, exact game assemblies, staged package and runtime state remain inaccessible.
- Existing custom Landmark, AssetBundle, custom ChunkPointType, persistence, multiplayer and asset-workflow blockers remain open.

## 2026-12-07 — fixture coverage update
- **ISSUE-022 — G0 fixture scope is intentionally partial:** executable checks now cover deterministic top-N retention and SUMMARY reserve convergence, but do not validate the full UWE-META/1 writer/parser, escaped-length accounting, terminal status semantics, or any Raft runtime integration. **Open.**
- **ISSUE-020 — Local validation environment unavailable:** remains open. No Windows device, local Obsidian vault, exact game assemblies or staged package were accessible in this run.
