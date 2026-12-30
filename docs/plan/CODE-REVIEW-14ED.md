**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-14ed-stroke-scale`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-14ED — [Medium] Scale strokes with transforms

Finding **SOLID-03** (Medium) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

Scale `stroke-width` together with the path when a transform is baked in.

## Context & constraints

Locations at `2d8272e`:

- `src/Enigma.Icons/SvgIconParser.cs:391-401`

- `IconLayer.StrokeWidth` is documented as view-box units, but only the path data is transformed.
- `UnspecifiedPaint_StaysNull` pins `StrokeWidth == null` for an untransformed layer without a width.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- Multiply the width, or its default of 1, by `sqrt(|det|)` of the composed transform.
- Leave `StrokeWidth` null when no width is given and the scale is 1, or when the layer has no stroke.

## Steps

1. Add the scale factor to `Matrix2D` and apply it in `BuildLayer`.
2. Test scale, nested scale, default width, rotation (unchanged) and non-uniform scale.
3. Document the non-uniform approximation in `IconLayer`, the README, SPEC §5 and `RELEASENOTES.md`.

## Acceptance criteria

- `scale(10)` with `stroke-width="2"` yields 20; without a width it yields 10.
- A rotation or translation leaves the width exactly as written.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- Exact non-uniform stroking: it needs path outlining.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Factor for a non-uniform transform? | Square root of the absolute determinant | Exact for uniform scales and area-preserving otherwise; the usual flattening convention | The larger axis scale: too thick; rejecting the document: breaks icons that render acceptably |
