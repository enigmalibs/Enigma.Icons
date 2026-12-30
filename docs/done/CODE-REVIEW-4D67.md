# CODE-REVIEW-4D67 — [Low] Normalize Phosphor icon names

**Branch:** `review/code-review-4d67-phosphor-name-normalization` · **Plan:** [`docs/plan/CODE-REVIEW-4D67.md`](../plan/CODE-REVIEW-4D67.md) · **Finding:** SOLID-08

## Summary

`PhosphorIconSet` missed icon names that `SvgIconSet` finds, such as `ADDRESS_BOOK` or `" acorn "`, although
`IIconSet` documents one rule. The string lookup now tries the shared `IconNameNormalizer` when the generated
lookup misses.

## Files/modules touched

- created: `tests/Enigma.Icons.Phosphor.UnitTests/IconNameParityTests.cs`
- modified: `RELEASENOTES.md`
- modified: `docs/SPEC.md`
- modified: `src/Enigma.Icons.Phosphor/PhosphorIconSet.cs`
- modified: `src/Enigma.Icons.Phosphor/README.md`
- modified: `tests/Enigma.Icons.Phosphor.UnitTests/EnumNameTests.cs`
- modified: `tests/Enigma.Icons.Phosphor.UnitTests/PhosphorIconSetTests.cs`

## Deviations & follow-ups

- The plan said that normalizing first would break `LetterCircleHV`. That icon does not exist, and the
  normalizer handles all 1,512 names. The order stays, for the reason now in the plan: no allocation for a
  kebab-case name.
- The test that pinned the old miss (`NameLookup_MissesOnARunOfUpperCaseLetters`) is removed, since the miss was
  the defect. The one for `PhosphorIconNames.TryParse`, whose behaviour is unchanged, stays.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 807 total, 807 passed, 0 failed, 0 skipped.
- 18 tests added: all 1,512 names in 11 spellings, looked up in both sets, plus 7 names both must miss. They
  fail without the second lookup.

## Decisions taken at build time

None beyond the plan.
