# CODE-REVIEW-B719 — [Low] Fix defaultVariant ParamName

**Branch:** `review/code-review-b719-default-variant-paramname` · **Plan:** [`docs/plan/CODE-REVIEW-B719.md`](../plan/CODE-REVIEW-B719.md) · **Finding:** EXC-02

## Summary

When `FromDirectory` or `FromAssembly` rejected `defaultVariant`, the exception's `ParamName` was `requested`, the
parameter of an internal helper. The helper's parameter now has the public name.

## Files/modules touched

- modified: `RELEASENOTES.md`
- modified: `src/Enigma.Icons/SvgIconSet.cs`
- modified: `tests/Enigma.Icons.UnitTests/SvgIconSetTests.cs`

## Deviations & follow-ups

- None.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 826 total, 826 passed, 0 failed, 0 skipped.
- 2 tests added (a blank variant, and `FromAssembly`) and 3 existing ones now assert `ParamName`. Four of the
  five failed before the rename. The fifth, a flat folder, is rejected elsewhere and already named the
  argument correctly.

## Decisions taken at build time

None beyond the plan.
