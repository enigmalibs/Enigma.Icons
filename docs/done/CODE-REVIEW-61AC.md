# CODE-REVIEW-61AC — [Low] Assert exact exception types

**Branch:** `review/code-review-61ac-exact-exception-asserts` · **Plan:** [`docs/plan/CODE-REVIEW-61AC.md`](../plan/CODE-REVIEW-61AC.md) · **Finding:** TEST-02

## Summary

The geometry cache's error test accepted any exception, so a `NullReferenceException` in the cache would have
passed as "malformed path data". Both assertions now expect `InvalidDataException`, the type Avalonia raises.

## Files/modules touched

- modified: `tests/Enigma.Icons.Avalonia.UnitTests/IconGeometryCacheTests.cs`

## Deviations & follow-ups

- None.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 839 total, 839 passed, 0 failed, 0 skipped.
- No `ThrowsAny<Exception>` remains in the solution. One `ThrowsAnyAsync<OperationCanceledException>` stays on
  purpose: a cancelled task may raise the derived `TaskCanceledException`.

## Decisions taken at build time

None beyond the plan.
