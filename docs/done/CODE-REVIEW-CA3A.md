# CODE-REVIEW-CA3A — [Low] Document Stretch=None overflow

**Branch:** `review/code-review-ca3a-stretch-none-docs` · **Plan:** [`docs/plan/CODE-REVIEW-CA3A.md`](../plan/CODE-REVIEW-CA3A.md) · **Finding:** STYLE-04

## Summary

A comment in `Icon` claimed that only `UniformToFill` can exceed the control's bounds. `Stretch="None"` can too, and
is not clipped. The comment, the `Stretch` XML docs, the README and SPEC §10.2 now say so and name `ClipToBounds`,
on the icon or on its parent, as the remedy. Behaviour is unchanged.

## Files/modules touched

- modified: `docs/SPEC.md`
- modified: `src/Enigma.Icons.Avalonia/Icon.cs`
- modified: `src/Enigma.Icons.Avalonia/README.md`
- modified: `tests/Enigma.Icons.Avalonia.UnitTests/IconControlTests.cs`

## Deviations & follow-ups

- None.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 1388 total, 1388 passed, 0 failed, 0 skipped.
- 1 theory with 3 cases added: it renders real pixels and checks that `None` paints over a neighbour, and that
  `ClipToBounds` on the icon or on its parent stops that.

## Decisions taken at build time

None beyond the plan.
