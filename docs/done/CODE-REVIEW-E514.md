# CODE-REVIEW-E514 — [Low] Document the xunit.v3 3.2.2 pin

**Branch:** `review/code-review-e514-xunit-pin` · **Plan:** [`docs/plan/CODE-REVIEW-E514.md`](../plan/CODE-REVIEW-E514.md) · **Finding:** TEST-03

## Summary

`xunit.v3` is held at 3.2.2 although 4.x is out, and nothing said why. `Directory.Packages.props` and SPEC §3.3 now
name the blocker, the date it was checked and what lifts it. The pin itself is unchanged.

## Files/modules touched

- modified: `Directory.Packages.props`
- modified: `docs/SPEC.md`

## Deviations & follow-ups

- None.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 839 total, 839 passed, 0 failed, 0 skipped.
- Checked on nuget.org on 2026-12-30: `Avalonia.Headless.XUnit` 12.2.2 requires `xunit.v3.extensibility.core`
  `[3.2.2, 4.0.0)`; `xunit.v3` is at 4.0.4.

## Decisions taken at build time

None beyond the plan.
