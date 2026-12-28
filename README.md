> **Current verified status — 2026-12-28:** PR #3 was squash-merged into `main` as `62b490c9b96291992f92147c2adcdb8fdc593cce`. Its repository-only G0 fixtures are now in main. PR-head CI run #22 (`50862138908`) passed with 76 assertions; post-merge main CI run #23 (`52349944143`) is queued, not yet passed. The fixtures are small local helper checks, **not** a production UWE-META writer/parser or full protocol conformance suite. RML 2.8.15 remains an unverified research baseline; runtime evidence remains limited to RML 2.8.10 / Raft 1.1.01. No local Windows/Obsidian/game access occurred in this update.

## Automation run update — 2026-12-21 (CI result)

- Corrected G0 fixture commit `e6e270e5e66abb112a079c87e45b38cfc06c78fb` passed GitHub Actions run `50861968889`: **76 assertions**, .NET SDK 8.0.428.
- The run verifies the content-only world-generation self-tests and isolated G0 fixture assertions; it does not compile/load the RML mod or test Raft runtime integration.
- PR #3 remains open. RML 2.8.15 remains a research baseline only; local compatibility is not verified.

## Automation run update — 2026-12-21

- Investigated PR #3 workflow run `49344312892`, which failed at the canonical top-N fixture assertion.
- Root cause: expected retained parents did not match the test's own full-key sort (`scope` is the first key). Correct retained values are `parent-1`, then `parent-9`.
- Corrected the assertion in `tests/WorldGeneration.SelfTests/Program.cs`; commit `e6e270e5e66abb112a079c87e45b38cfc06c78fb`.
- Follow-up CI is pending; PR #3 remains open and no merge is claimed. No Raft runtime or local environment was accessed.

## Automation run update — 2026-12-14

- G0 fixture checks now also cover UWE-META escaping, committed-stream counters, and truncation precedence.
- Commit: `afc400da535e31e1e35cb490e7fa59a9b4b8b682`; fresh CI pending.
- Public RaftModding sources list RML 2.8.15 for Raft Update 1.1 (released 2026-12-13). The project's runtime evidence remains limited to RML 2.8.10 until a local retest.

# Raft: Ultimate World Expansion

Глобальный мод для **Raft**. Проект находится на ранней стадии: подтверждённая совместимость и безопасное ядро важнее количества контента.

## Текущее состояние

- Raft: **1.1.01** (Steam build **22312909**)
- Raft Mod Loader: **2.8.10**
- Последний кандидат: **v0.1.2 — read-only World Probe**
- v0.1.1 read-only probe: **runtime confirmed**
- v0.1.2 build/package and file staging: **historical reports; not freshly verified**
- v0.1.2 in-game load/probe: **not confirmed**
- v0.1.3: **not implemented**; metadata-only design scope only
- G0.3.2: diagnostic overflow/determinism audit completed; seven design amendments identified
- G0.3.3: schema-aligned reconciliation proposal drafted; **not normative**, formal G0 approval pending
- Custom island/world generation: **not implemented**
- Latest main CI run 42664948843: **PASS**, 69 data-only assertions on .NET SDK 8.0.427; not an RML/game integration test
- Current work: repository-only G0 design reconciliation; no local build or game launch

## Project documentation

- [Master Prompt](00%20%E2%80%94%20MASTER%20PROMPT.md)
- [Roadmap](01%20%E2%80%94%20Roadmap.md)
- [Technical Audit](02%20%E2%80%94%20Technical%20Audit.md)
- [Architecture](03%20%E2%80%94%20Architecture.md)
- [Modules](04%20%E2%80%94%20Modules.md)
- [Testing](05%20%E2%80%94%20Testing.md)
- [Changelog](06%20%E2%80%94%20Changelog.md)
- [Known Issues](07%20%E2%80%94%20Known%20Issues.md)
- [RML API map](01%20%E2%80%94%20Research/RML%20API%20map.md)
- [World Generation API Audit](01%20%E2%80%94%20Research/World%20Generation%20API%20Audit.md)
- [AssetBundle and Landmark Integration Plan](01%20%E2%80%94%20Research/AssetBundle%20and%20Landmark%20Integration%20Plan.md)
- [First Landmark Prototype Specification](01%20%E2%80%94%20Research/First%20Landmark%20Prototype%20Specification.md)

## Development rules

1. Do not invent game APIs or claim unverified compatibility.
2. Keep static findings separate from runtime-confirmed findings.
3. Make small, reviewable commits and preserve rollback points.
4. Do not change original saves or live game state during research.
5. Do not mark v0.1.2 runtime-tested until an actual in-game result is recorded.
6. Keep proprietary game binaries, local build outputs, backups, logs and packaged releases out of the source repository unless explicitly reviewed.

## Build

The RML project source and Core source are under their respective directories. The RML `.csproj` uses overridable MSBuild properties: `RaftDir` (default Steam install), `RmlDataDir` (default `%APPDATA%\\RaftModLoader`), `RmlPublicizedDir`, and `RmlBinariesDir`. The Core build script accepts the `RAFT_DIR` environment variable (default Steam install). Set these values for non-standard installations before building. These path-portability edits have not yet been compiled on a second machine.
- [Landmark API Evidence Matrix](01%20%E2%80%94%20Research/Landmark%20API%20Evidence%20Matrix.md)
- [v0.1.2 Diagnostic Source Review](01%20%E2%80%94%20Research/v0.1.2%20Diagnostic%20Source%20Review.md)

- [v0.1.3 Metadata Probe Implementation Plan](01%20%E2%80%94%20Research/v0.1.3%20Metadata%20Probe%20Implementation%20Plan.md)
- [v0.1.3 Type Discovery and Reflection Safety Specification](01%20%E2%80%94%20Research/v0.1.3%20Type%20Discovery%20and%20Reflection%20Safety%20Specification.md)
- [v0.1.3 UWE-META/1 Output Schema](01%20%E2%80%94%20Research/v0.1.3%20UWE-META-1%20Output%20Schema.md)
- [v0.1.3 G0.3.1 Output Budget Reservation Protocol](01%20%E2%80%94%20Research/v0.1.3%20G0.3.1%20Output%20Budget%20Reservation%20Protocol.md)
- [v0.1.3 G0.3.2 Diagnostic Overflow and Determinism Audit](01%20%E2%80%94%20Research/v0.1.3%20G0.3.2%20Diagnostic%20Overflow%20and%20Determinism%20Audit.md)
- [v0.1.3 G0.3.3 Diagnostic Protocol Reconciliation](01%20%E2%80%94%20Research/v0.1.3%20G0.3.3%20Diagnostic%20Protocol%20Reconciliation.md) — proposed, not approved
- [World Biome Catalog](Content/World/biomes.json) — four biome definitions.
- [World Resource Catalog](Content/World/resources.json) — 16 resource identities and biome/source tags.
- [Island Archetype Catalog](Content/World/islands.json) — eight island and landmark blueprints.
- RML startup now attempts read-only loading and validation of the three embedded catalogs; runtime verification is pending.


Diagnostic source review: `01 — Research/v0.1.2 Diagnostic Boundedness Audit.md`.

- Added repository-only executable G0 fixture checks to the existing self-test program; fresh CI result pending for commit `dd46ca2f3cff55c4cd1fea6339cdefec24b9f1a9`.
