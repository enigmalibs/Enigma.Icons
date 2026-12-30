# CODE-REVIEW-EE62 — [Low] Test the net8.0 builds

**Branch:** `review/code-review-ee62-test-net8` · **Plan:** [`docs/plan/CODE-REVIEW-EE62.md`](../plan/CODE-REVIEW-EE62.md) · **Finding:** STYLE-01

## Summary

The packages ship `net8.0` builds that no test had ever run. The three library test projects now target `net8.0` and
`net10.0`, so all 543 library tests run against both builds. The published target frameworks are unchanged.

## Files/modules touched

- modified: `docs/SPEC.md`
- modified: `tests/Enigma.Icons.Avalonia.UnitTests/Enigma.Icons.Avalonia.UnitTests.csproj`
- modified: `tests/Enigma.Icons.Phosphor.UnitTests/Enigma.Icons.Phosphor.UnitTests.csproj`
- modified: `tests/Enigma.Icons.UnitTests/Enigma.Icons.UnitTests.csproj`

## Deviations & follow-ups

- The plan first said to drop `net8.0`. SPEC §7.3 forbids a builder to change the target frameworks, and
  `docs/RELEASE.md` wants the owner to confirm such a change. The review offers testing as the alternative.
- Still open for the owner: .NET 8 has been out of support since 2026-11-10. Dropping it means changing three csproj
  files, SPEC §0 and §7.3, the READMEs and the release notes, and it breaks `net8.0` users of
  `Enigma.Icons.Avalonia`.
- Where the .NET 8 runtime is missing, as on this machine, the tests run the `net8.0` build on a newer one.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 1382 total, 1382 passed, 0 failed, 0 skipped.
- The suite grew from 839 to 1,382 results: the same tests, 543 of them twice.
- The three suites were also run once on a real .NET 8.0.24 runtime, from self-contained scratch builds:
  301 + 150 + 92 passed, 0 failed.

## Decisions taken at build time

None beyond the plan.
