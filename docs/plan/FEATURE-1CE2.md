**Status:** TODO
**Type:** FEATURE
**Branch:** `feature/feature-1ce2-release-1-1-1`
**Run:** feature/2026-12-30-drop-net8-release

# FEATURE-1CE2 — Release 1.1.1

## Objective

Prepare 1.1.1 of `Enigma.Icons`, `Enigma.Icons.Phosphor` and `Enigma.Icons.Avalonia`, up to the point where
only the outward-facing commands of `docs/RELEASE.md` remain.

## Context & constraints

- Builds on `FEATURE-6E04`, the only change since 1.1.0, which is published and tagged.
- The owner chose the number. By SemVer a dropped target framework is a breaking change, so the notes must
  say plainly who is affected: a patch number does not suggest it.
- The packages were reviewed the same day (`FEATURE-8BCE`). What is still outdated is held back on purpose:
  the Avalonia set, `xunit.v3` 4.x and `Microsoft.Extensions.Hosting` 11.x.

## Steps

1. `<Version>` and `<PackageReleaseNotes>` in the three csprojs.
2. `RELEASENOTES.md`: name the three `(unreleased)` sections `v1.1.1` and complete them.
3. The what's-new callout of the root README.
4. `docs/RELEASE.md` and `CLAUDE.md`, where the release makes them wrong.
5. Pack in a scratch clone with `packaging/pack.sh` and inspect the packages.

## Acceptance criteria

- The three csprojs say 1.1.1, and no `(unreleased)` heading is left.
- The notes of each package say who can no longer install it, or which build they now get.
- Package validation against 1.1.0 reports the dropped target framework and nothing else.
- Each package holds the icon, a README and `LICENSE.md`, only Phosphor holds `THIRD-PARTY-NOTICES.md`, and
  the nuspecs carry the right version, notes and dependencies.
- Projects that reference the packed 1.1.1 packages behave as the notes say, on `net10.0` and `net8.0`.
- The Release build has 0 warnings and the whole suite passes in Release.

## Out of scope

- The merge to `main`, the tag, the push and `dotnet nuget push`: they are the user's.
- Dependency updates.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| 1.1.1, although a target framework is dropped? | Yes | The owner asked for this number | 2.0.0, which SemVer and `docs/RELEASE.md` point to |
| Release all three packages? | Yes | They always share one version and one tag, and all three change | The Avalonia package alone |
| Update the dependencies? | No | Reviewed the same day, and nothing newer has appeared that is not held back | Raising the Avalonia minimum |
