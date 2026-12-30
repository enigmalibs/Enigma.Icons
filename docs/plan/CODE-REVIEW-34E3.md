**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-34e3-currentcolor-strokes`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-34E3 — [High] Render currentColor strokes

Finding **SOLID-01** (High) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

An SVG drawn with `stroke="currentColor"` must render as an outline in the caller's brush instead of as nothing.

## Context & constraints

Locations at `2d8272e`:

- `src/Enigma.Icons/Internal/SvgStyleContext.cs:157-160`
- `src/Enigma.Icons/IconLayer.cs:71`
- `src/Enigma.Icons.Avalonia/IconGlyphExtensions.cs:145-148`
- `tests/Enigma.Icons.UnitTests/SvgIconParserPaintTests.cs:38-44`

- `SvgStyleContext.Merge` maps `currentColor` to null for both paints. Null means "use the supplied brush" for a fill, but `IconLayer.IsStroked` reads a null stroke as *not stroked*.
- `IconLayer` is public API of a package that is already on nuget.org (1.0.0), so the change is additive in shape and recorded in `RELEASENOTES.md`.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- `fill`: `currentColor` still normalizes to null. `stroke`: it is kept as the canonical literal `currentColor`, whatever its casing in the source, and still overrides an inherited stroke.
- `ResolveStrokeBrush` maps `currentColor` (case-insensitive) to the supplied brush without attempting to parse it.

## Steps

1. Split the paint handling in `SvgStyleContext.Merge` into fill and stroke.
2. Teach `ResolveStrokeBrush` about `currentColor`.
3. Replace `StrokeCurrentColor_NormalizesToNull` with a test that expects a stroked layer; add casing, inheritance and override cases.
4. Add a render test: `fill="none" stroke="currentColor"` draws with the supplied brush.
5. Update the `IconLayer` docs, the paint table in `src/Enigma.Icons/README.md`, SPEC §5.1 and §10.1, and `RELEASENOTES.md`.

## Acceptance criteria

- A `fill="none" stroke="currentColor"` icon yields `IsFilled == false`, `IsStroked == true`, and draws in the caller's brush through both `Icon` and `ToDrawing`.
- A child's `currentColor` stroke overrides an ancestor's explicit colour.
- Fill behaviour is unchanged.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- Unparseable stroke paints (EXC-04) and stroke scaling (SOLID-03).

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| How is a `currentColor` stroke represented? | The literal string `currentColor` in `IconLayer.Stroke` | No new public member; third-party renderers can already read the raw paint | A new `UsesCurrentColor` flag: more API for the same information |
| What do consumers that parse `Stroke` themselves see? | A release note names the new value | They received null, and drew nothing, before | Leaving it undocumented |
