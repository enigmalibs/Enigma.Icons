# CODE-REVIEW-44E1 — [High] Keep view box in drawing images

**Branch:** `review/code-review-44e1-drawing-image-viewbox` · **Plan:** [`docs/plan/CODE-REVIEW-44E1.md`](../plan/CODE-REVIEW-44E1.md) · **Finding:** XAML-01

## Summary

A `DrawingImage` without a `Viewbox` measures its ink, so `Minus` became a 192 x 16 strip stretched across a
square slot while other icons were enlarged by other amounts. `ToDrawingImage` now sets the image's
`Viewbox` from the glyph, and `{ei:IconImage}` inherits the fix because it calls the same method.

## Files/modules touched

- modified: `RELEASENOTES.md`
- modified: `docs/SPEC.md`
- modified: `src/Enigma.Icons.Avalonia/IconGlyphExtensions.cs`
- modified: `src/Enigma.Icons.Avalonia/README.md`
- modified: `tests/Enigma.Icons.Avalonia.UnitTests/IconGlyphExtensionsDrawingTests.cs`
- modified: `tests/Enigma.Icons.Avalonia.UnitTests/MarkupExtensionTests.cs`

## Deviations & follow-ups

- Consumer-visible: icons shown through `Image.Source` are drawn at their designed size, which is slightly
  smaller than before for most of them. `RELEASENOTES.md` says so.
- `ToGeometry` and `{ei:IconGeometry}` still scale by ink, because a `Geometry` has nowhere to store a view
  box. The README now explains when that matters.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 690 total, 690 passed, 0 failed, 0 skipped.
- 3 tests added: `Minus` and `Acorn` have the same size, a view box that does not start at 0,0 is preserved,
  and the markup extension reports the view box.

## Decisions taken at build time

None beyond the plan.
