# CODE-REVIEW-6E4D — [Medium] Reject folders without icons

**Branch:** `review/code-review-6e4d-empty-icon-folders` · **Plan:** [`docs/plan/CODE-REVIEW-6E4D.md`](../plan/CODE-REVIEW-6E4D.md) · **Finding:** SOLID-04

## Summary

Two traps in `SvgIconSet.FromDirectory` are gone. A subfolder without icons no longer counts as a variant, so
a `.git` folder cannot become the default variant. A flat folder read with the default arguments now throws
an `ArgumentException` for `variantsFromSubfolders` instead of returning an empty set.

## Files/modules touched

- modified: `RELEASENOTES.md`
- modified: `docs/SPEC.md`
- modified: `src/Enigma.Icons/README.md`
- modified: `src/Enigma.Icons/SvgIconSet.cs`
- modified: `tests/Enigma.Icons.UnitTests/SvgIconSetTests.cs`

## Deviations & follow-ups

- Consumer-visible: code that passed a flat folder and ignored the empty result now gets an exception. A
  folder with no icon anywhere still returns an empty set, so an app can point at a folder the user has not
  filled yet.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 715 total, 715 passed, 0 failed, 0 skipped.
- 4 tests added: icon-less folder ignored, icon-less folder refused as default variant, flat folder rejected
  with the right `ParamName`, empty root accepted.

## Decisions taken at build time

None beyond the plan.
