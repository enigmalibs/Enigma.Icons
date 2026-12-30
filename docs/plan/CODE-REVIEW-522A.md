**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-522a-fill-rule`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-522A — [Medium] Apply the parsed fill rule

Finding **SOLID-02** (Medium) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

Fill every layer with the fill rule the parser captured.

## Context & constraints

Locations at `2d8272e`:

- `src/Enigma.Icons.Avalonia/IconGeometryCache.cs:55`
- `src/Enigma.Icons.Avalonia/IconGlyphExtensions.cs:58`
- `src/Enigma.Icons.Avalonia/IconGlyphExtensions.cs:64`
- `src/Enigma.Icons.Avalonia/IconGlyphExtensions.cs:100`

- `Geometry.Parse` defaults to even-odd; SVG defaults to nonzero. A scratch probe confirmed that an `F1`/`F0` prefix selects the rule and that malformed data still raises the same exception.
- If path data already starts with its own `F` token the last token wins, so a prefix never overrides explicit data.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- One internal helper, `LayerGeometry.Parse(IconLayer)`, prefixes the rule and is the only caller of `Geometry.Parse` in the package.

## Steps

1. Add the helper and use it at the four sites.
2. Test two same-direction overlapping subpaths under both rules, through `ToGeometry`, `ToDrawing` and the cache.
3. Update SPEC §10.1 and `RELEASENOTES.md`.

## Acceptance criteria

- The overlap is solid under nonzero and a hole under even-odd on every path.
- `grep` finds a single `Geometry.Parse` call under `src/Enigma.Icons.Avalonia`.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- The combined multi-layer geometry keeps its existing group rule.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Prefix or `StreamGeometryContext.SetFillRule`? | Prefix | Keeps Avalonia's own parser and its exceptions | Replaying the path through a context: a second path parser to maintain |
