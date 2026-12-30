# CODE-REVIEW-14ED — [Medium] Scale strokes with transforms

**Branch:** `review/code-review-14ed-stroke-scale` · **Plan:** [`docs/plan/CODE-REVIEW-14ED.md`](../plan/CODE-REVIEW-14ED.md) · **Finding:** SOLID-03

## Summary

A transform was baked into the path data but not into the stroke width, so an outline under
`transform="scale(10)"` came out ten times too thin. The parser now multiplies the width, or its default of
1, by the square root of the absolute determinant of the composed transform.

## Files/modules touched

- modified: `RELEASENOTES.md`
- modified: `docs/SPEC.md`
- modified: `src/Enigma.Icons/IconLayer.cs`
- modified: `src/Enigma.Icons/Internal/Matrix2D.cs`
- modified: `src/Enigma.Icons/README.md`
- modified: `src/Enigma.Icons/SvgIconParser.cs`
- modified: `tests/Enigma.Icons.UnitTests/SvgIconParserTransformTests.cs`

## Deviations & follow-ups

- Consumer-visible for SVGs that combine a scale with a stroke; recorded in `RELEASENOTES.md`.
- Non-uniform scales and skews get an average width, documented on `IconLayer.StrokeWidth`, in the README and
  in SPEC §5.1.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 711 total, 711 passed, 0 failed, 0 skipped.
- 14 tests added: up and down scaling, mirroring, a non-uniform scale, a degenerate scale, rotations that must
  leave the width untouched, the default width, an unstroked layer, and nested transforms.

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| What about rounding under a rotation? | A factor within 1e-12 of 1 is treated as 1 | `sin² + cos²` does not always round to 1, and a rotated width should be exactly what the file says |
