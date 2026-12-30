# CODE-REVIEW-473A — [Low] Resolve stroke brushes once

**Branch:** `review/code-review-473a-stroke-brush-cache` · **Plan:** [`docs/plan/CODE-REVIEW-473A.md`](../plan/CODE-REVIEW-473A.md) · **Finding:** EXC-04

## Summary

`Icon` resolved each layer's stroke paint on every render. A paint such as `url(#gradient)` cost a thrown and
caught exception per frame, and a valid colour was parsed again each time. The brush is now parsed once per
glyph, without exceptions, and cached beside the geometry in `IconGeometryCache`.

## Files/modules touched

- modified: `docs/SPEC.md`
- modified: `src/Enigma.Icons.Avalonia/Icon.cs`
- modified: `src/Enigma.Icons.Avalonia/IconGeometryCache.cs`
- modified: `src/Enigma.Icons.Avalonia/IconGlyphExtensions.cs`
- modified: `tests/Enigma.Icons.Avalonia.UnitTests/IconGeometryCacheTests.cs`
- modified: `tests/Enigma.Icons.Avalonia.UnitTests/LayerGeometryTests.cs`
- modified: `tests/Enigma.Icons.Avalonia.UnitTests/LayerPaintTests.cs`

## Deviations & follow-ups

- None.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 832 total, 832 passed, 0 failed, 0 skipped.
- 4 tests added: one brush instance across two renders, and `currentColor`, `url(#gradient)` and an invalid
  name following the foreground with no first-chance exception.
- Checked that they can fail: without the cache the first one does, and with a throwing parser the last three.

## Decisions taken at build time

None beyond the plan.
