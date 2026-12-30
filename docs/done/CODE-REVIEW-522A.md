# CODE-REVIEW-522A — [Medium] Apply the parsed fill rule

**Branch:** `review/code-review-522a-fill-rule` · **Plan:** [`docs/plan/CODE-REVIEW-522A.md`](../plan/CODE-REVIEW-522A.md) · **Finding:** SOLID-02

## Summary

Every layer went through a bare `Geometry.Parse`, which fills even-odd, so the captured `FillRule` was lost
and overlapping artwork showed holes. One internal helper, `LayerGeometry.Parse`, now prefixes the path data
with the layer's rule and is the only caller of `Geometry.Parse` in the package.

## Files/modules touched

- created: `src/Enigma.Icons.Avalonia/LayerGeometry.cs`
- created: `tests/Enigma.Icons.Avalonia.UnitTests/LayerGeometryTests.cs`
- modified: `Directory.Packages.props`
- modified: `RELEASENOTES.md`
- modified: `docs/SPEC.md`
- modified: `src/Enigma.Icons.Avalonia/IconGeometryCache.cs`
- modified: `src/Enigma.Icons.Avalonia/IconGlyphExtensions.cs`
- modified: `tests/Enigma.Icons.Avalonia.UnitTests/Enigma.Icons.Avalonia.UnitTests.csproj`
- modified: `tests/Enigma.Icons.Avalonia.UnitTests/TestAppBuilder.cs`
- modified: `tests/Enigma.Icons.Avalonia.UnitTests/TestSupport/TestGlyphs.cs`

## Deviations & follow-ups

- Added to the plan: the renderer tests now run on Skia. The headless stub's `FillContains` is a bounds
  check, so the even-odd tests failed on correct code and the nonzero ones passed on any code. This needs a
  test-only reference to `Avalonia.Skia` 12.1.0, part of the Avalonia set the apps already resolve. No
  package under `src/` changes its dependencies.
- Built-in icons do not change: a scratch program rendered all 9,072 Phosphor glyphs under both rules at
  128 px, and none differed.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 697 total, 697 passed, 0 failed, 0 skipped.
- 7 tests added: both rules through `ToGeometry`, `ToDrawing` and the control's cache, and a two-layer
  geometry whose children keep different rules.
- 1 of 3 fix cycles used (the switch to Skia).

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| How are fill rules tested? | On the real Skia backend for the whole test project | The stub cannot observe them; the studio tests already work this way |
