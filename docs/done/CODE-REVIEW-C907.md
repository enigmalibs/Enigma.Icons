# CODE-REVIEW-C907 — [Low] Centralize ImplicitUsings

**Branch:** `review/code-review-c907-central-implicit-usings` · **Plan:** [`docs/plan/CODE-REVIEW-C907.md`](../plan/CODE-REVIEW-C907.md) · **Finding:** STYLE-03

## Summary

`ImplicitUsings` was set to `disable` in all 11 project files. It is now set once, in `Directory.Build.props`, so a
new project gets it without anyone remembering.

## Files/modules touched

- modified: `CLAUDE.md`
- modified: `Directory.Build.props`
- modified: `docs/SPEC.md`
- modified: `samples/Enigma.Icons.Avalonia.Gallery/Enigma.Icons.Avalonia.Gallery.csproj`
- modified: `src/Enigma.Icons.Avalonia/Enigma.Icons.Avalonia.csproj`
- modified: `src/Enigma.Icons.Phosphor/Enigma.Icons.Phosphor.csproj`
- modified: `src/Enigma.Icons/Enigma.Icons.csproj`
- modified: `tests/Enigma.Icons.AppIconStudio.UnitTests/Enigma.Icons.AppIconStudio.UnitTests.csproj`
- modified: `tests/Enigma.Icons.Avalonia.UnitTests/Enigma.Icons.Avalonia.UnitTests.csproj`
- modified: `tests/Enigma.Icons.Generator.UnitTests/Enigma.Icons.Generator.UnitTests.csproj`
- modified: `tests/Enigma.Icons.Phosphor.UnitTests/Enigma.Icons.Phosphor.UnitTests.csproj`
- modified: `tests/Enigma.Icons.UnitTests/Enigma.Icons.UnitTests.csproj`
- modified: `tools/Enigma.Icons.AppIconStudio/Enigma.Icons.AppIconStudio.csproj`
- modified: `tools/Enigma.Icons.Generator/Enigma.Icons.Generator.csproj`

## Deviations & follow-ups

- SPEC §3.2 asked for the property in every csproj so that it is visible there. The SPEC and rule 2 of `CLAUDE.md`
  now say the opposite. Reverting this commit restores the old convention.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 1382 total, 1382 passed, 0 failed, 0 skipped.
- `dotnet msbuild -getProperty:ImplicitUsings` returns `disable` for all 11 projects. No test was added.

## Decisions taken at build time

None beyond the plan.
