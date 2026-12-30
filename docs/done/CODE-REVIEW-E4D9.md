# CODE-REVIEW-E4D9 — [Low] Evict only the failed cache entry

**Branch:** `review/code-review-e4d9-exact-cache-eviction` · **Plan:** [`docs/plan/CODE-REVIEW-E4D9.md`](../plan/CODE-REVIEW-E4D9.md) · **Finding:** EXC-03

## Summary

After a failed parse, `SvgIconSet` removed the cache entry by key. When several callers shared the failure, a late
one could remove a healthy entry that had replaced it, and the next lookup returned a second instance of the same
glyph. The clean-up now removes the entry only if it still holds the failed value.

## Files/modules touched

- modified: `docs/done/CODE-REVIEW-B719.md`
- modified: `src/Enigma.Icons/SvgIconSet.cs`
- modified: `tests/Enigma.Icons.UnitTests/SvgIconSetTests.cs`

## Deviations & follow-ups

- Corrected `docs/done/CODE-REVIEW-B719.md`: it said five tests failed before that fix, but it was four.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 828 total, 828 passed, 0 failed, 0 skipped.
- 2 tests added: the interleaving step by step on the clean-up method, and a failed parse retried after the
  file is repaired. The second passed before the fix too, and guards the behaviour that must not change.
- The race itself is not reproduced through the public API, which offers no deterministic way to order it.

## Decisions taken at build time

None beyond the plan.
