# CODE-REVIEW-246E — [Medium] Fix size-limit overflow

**Branch:** `review/code-review-246e-size-limit-overflow` · **Plan:** [`docs/plan/CODE-REVIEW-246E.md`](../plan/CODE-REVIEW-246E.md) · **Finding:** EXC-01

## Summary

With `MaxDocumentBytes = int.MaxValue`, the bounded stream read computed `limit + 1` in `int`, overflowed, read
nothing and reported "The SVG document is empty." The count is now a `long`. The string overload was not
affected.

## Files/modules touched

- modified: `RELEASENOTES.md`
- modified: `src/Enigma.Icons/SvgIconParser.cs`
- modified: `tests/Enigma.Icons.UnitTests/SvgIconParserErrorTests.cs`

## Deviations & follow-ups

- None.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 732 total, 732 passed, 0 failed, 0 skipped.
- 3 tests added: a stream with the limit lifted, one exactly at the limit, and one a byte over it. The first
  failed before the fix with the misleading "empty" message.

## Decisions taken at build time

None beyond the plan.
