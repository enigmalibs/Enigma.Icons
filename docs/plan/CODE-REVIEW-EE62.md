**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-ee62-drop-net8`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-EE62 — [Low] Drop the net8.0 target

Finding **STYLE-01** (Low) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

Stop shipping `net8.0` builds, which are out of support and untested.

## Context & constraints

Locations at `2d8272e`:

- `src/Enigma.Icons/Enigma.Icons.csproj:7`
- `src/Enigma.Icons.Phosphor/Enigma.Icons.Phosphor.csproj:7`
- `src/Enigma.Icons.Avalonia/Enigma.Icons.Avalonia.csproj:10`

- .NET 8 support ended on 2026-11-10. The house set is `net10.0`, plus `netstandard2.0` for libraries.
- The review asked for a decision *before publishing 1.0.0*, but 1.0.0 is already on nuget.org with `net8.0`. Dropping it is therefore a breaking change for `net8.0` users of `Enigma.Icons.Avalonia`; the two lower packages still serve them through `netstandard2.0`.
- SPEC §7.3 records the current set as the owner's decision.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- Drop `net8.0` from the three packages, in a commit of its own so that it can be reverted alone.
- Mark it as breaking in `RELEASENOTES.md`; the version number is the maintainer's decision.

## Steps

1. Change the three csproj files and remove conditions that only served `net8.0`.
2. Update SPEC §7.3 and the related sections, `docs/RELEASE.md`, the READMEs and `RELEASENOTES.md`.
3. Pack the three packages to a scratch folder and list their `lib/` folders.

## Acceptance criteria

- The packages hold `netstandard2.0` + `net10.0`, `netstandard2.0` + `net10.0`, and `net10.0`.
- No document still promises `net8.0`.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- Bumping `<Version>`, tagging and publishing.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Drop it, or keep it and test it? | Drop | Out-of-support runtimes get no fixes, the house rules exclude them, and the suite cannot run on this machine's runtimes | Keep and add `net8.0` test targets |
| Does the SPEC's owner decision block this? | No, but the report flags it | It predates the end of support, and the review asks for exactly this decision | Skipping the item |
