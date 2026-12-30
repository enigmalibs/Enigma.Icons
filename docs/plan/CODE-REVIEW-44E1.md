**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-44e1-drawing-image-viewbox`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-44E1 — [High] Keep view box in drawing images

Finding **XAML-01** (High) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

`ToDrawingImage` and `{ei:IconImage}` must report the glyph's view box as the image size, so a row of icons shares one scale.

## Context & constraints

Locations at `2d8272e`:

- `src/Enigma.Icons.Avalonia/IconGlyphExtensions.cs:125-126`
- `src/Enigma.Icons.Avalonia/Markup/IconImageExtension.cs:59-60`

- Measured in a scratch project on Avalonia 12.1.0: `minus` reports 192 x 16 without `DrawingImage.Viewbox`, and 256 x 256 with it.
- 1.0.0 is published, so this changes how existing usages look; it goes into `RELEASENOTES.md` as a behaviour change.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- `ToDrawingImage` sets `Viewbox` from `glyph.ViewBox`; the markup extension inherits the fix because it calls the same method.

## Steps

1. Set `Viewbox` in `ToDrawingImage`, keeping both null guards.
2. Assert the image size for `Minus` through the method and through the markup extension, plus a glyph whose view box does not start at 0,0.
3. Correct SPEC §10.1, the package README and `RELEASENOTES.md`.

## Acceptance criteria

- `Minus` and `Acorn` images both measure 256 x 256.
- A non-zero view-box origin is preserved.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- `ToGeometry` / `{ei:IconGeometry}`: a `Geometry` has no view box to carry; the README says so.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Opt-in parameter or new default? | New default | The old size is a defect: no caller can want a per-icon scale by accident | An optional `bool` parameter: keeps the bug for everyone who does not read the docs |
