**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-ee62-test-net8`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-EE62 — [Low] Test the net8.0 builds

Finding **STYLE-01** (Low) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

> **Changed at build time (2026-12-30).** This plan first said to drop `net8.0`. SPEC §7.3 forbids a builder to
> change the target frameworks and `docs/RELEASE.md` wants such a change confirmed by the owner, so the SPEC
> wins. The finding offers a second fix, testing the `net8.0` builds, and that is what this item does.

## Objective

Stop shipping `net8.0` builds that no test has ever run.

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

- Keep the published target frameworks. Add `net8.0` to the three library test projects.
- Roll forward to a newer runtime where .NET 8 is not installed: the `net8.0` assemblies still run.
- Leave dropping `net8.0` to the owner, as a breaking change of its own.

## Steps

1. Multi-target the three test projects.
2. Update SPEC §3.4 and §12.
3. Run the suites once on a real .NET 8 runtime.

## Acceptance criteria

- Every library test runs against the `net8.0` and the `net10.0` build.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- Bumping `<Version>`, tagging and publishing.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Drop it, or keep it and test it? | Keep and test | The SPEC and the release runbook reserve the target frameworks for the owner, and 1.0.0 is published with `net8.0` | Dropping it: breaks `net8.0` users of `Enigma.Icons.Avalonia` |
