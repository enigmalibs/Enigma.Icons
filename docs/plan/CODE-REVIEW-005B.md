**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-005b-extension-blocks`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-005B — [Low] Use C# 14 extension blocks

Finding **SOLID-07** (Low) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

Declare the glyph conversions in a C# 14 extension block.

## Context & constraints

Locations at `2d8272e`:

- `src/Enigma.Icons.Avalonia/IconGlyphExtensions.cs:49`
- `src/Enigma.Icons.Avalonia/IconGlyphExtensions.cs:83`
- `src/Enigma.Icons.Avalonia/IconGlyphExtensions.cs:125`

- The compiled static methods stay the same, so the change is source- and binary-compatible. Tests call the static form.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- One `extension(IconGlyph glyph)` block holds `ToGeometry`, `ToDrawing` and `ToDrawingImage`.

## Steps

1. Convert the three methods, keeping their XML docs.
2. Compare the public API of the assembly before and after.
3. Update the signatures in SPEC §10.1.

## Acceptance criteria

- Both `glyph.ToDrawing(brush)` and `IconGlyphExtensions.ToDrawing(glyph, brush)` compile.
- No public method signature changes.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- Any behaviour change.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Convert, or record an exception in the SPEC? | Convert | The SPEC only mirrors the code; the house form costs nothing here | Recording an exception |
