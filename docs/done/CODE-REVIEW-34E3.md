# CODE-REVIEW-34E3 — [High] Render currentColor strokes

**Branch:** `review/code-review-34e3-currentcolor-strokes` · **Plan:** [`docs/plan/CODE-REVIEW-34E3.md`](../plan/CODE-REVIEW-34E3.md) · **Finding:** SOLID-01

## Summary

The parser turned `currentColor` into null for strokes as well as fills. For a stroke, null means "not
stroked", so an outline icon in the style of Lucide, Feather or Tabler was neither filled nor stroked and
drew nothing. The parser now keeps `currentColor` as the stroke value, and the renderer maps it to the
caller's brush. Fills are untouched.

## Files/modules touched

- modified: `RELEASENOTES.md`
- modified: `docs/SPEC.md`
- modified: `src/Enigma.Icons.Avalonia/IconGlyphExtensions.cs`
- modified: `src/Enigma.Icons.Avalonia/README.md`
- modified: `src/Enigma.Icons/IconLayer.cs`
- modified: `src/Enigma.Icons/Internal/SvgStyleContext.cs`
- modified: `src/Enigma.Icons/README.md`
- modified: `tests/Enigma.Icons.Avalonia.UnitTests/LayerPaintTests.cs`
- modified: `tests/Enigma.Icons.UnitTests/SvgIconParserPaintTests.cs`

## Deviations & follow-ups

- Consumer-visible: `IconLayer.Stroke` can now be `"currentColor"`. Recorded in `RELEASENOTES.md` under
  `(unreleased)` headings, because 1.0.0 is already on nuget.org.
- `CLAUDE.md` still says that 1.0.0 was never published and that the repository has no remote. Both are out
  of date; left for the maintainer, since this change did not cause it.

## Build/test evidence

- Run baseline, on the run branch after the planning commit: 0 warnings, 0 errors; 679 passed, 0 failed, 0 skipped; generator `--check` exit 0.
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 687 total, 687 passed, 0 failed, 0 skipped.
- 8 tests added: casing, paint set on the root `<svg>`, both override directions, the supplied brush, and an
  outline SVG rendered end to end through `Icon`. The test that pinned the old behaviour was replaced.

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Which spelling does the parser emit? | The canonical `currentColor`, whatever the source casing | A consumer needs one comparison, not three |
| Does the renderer rely on that spelling? | No, it compares case-insensitively | A hand-built `IconLayer` stores what it was given |
