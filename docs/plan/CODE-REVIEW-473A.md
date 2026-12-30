**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-473a-stroke-brush-cache`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-473A — [Low] Resolve stroke brushes once

Finding **EXC-04** (Low) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

Resolve a layer's stroke brush once per glyph instead of on every render.

## Context & constraints

Locations at `2d8272e`:

- `src/Enigma.Icons.Avalonia/IconGlyphExtensions.cs:190-201`
- `src/Enigma.Icons.Avalonia/Icon.cs:314`

- `url(#g)` costs an exception and a catch per layer per frame; valid colours are re-parsed each time.
- A scratch probe showed that `Color.TryParse` accepts the same inputs as `Brush.Parse` and does not throw.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- Use `Color.TryParse` and an immutable brush.
- Keep the result beside the geometry in `IconGeometryCache`; null means "use the supplied brush".

## Steps

1. Cache geometry and brush together per layer.
2. Use the cached brush in `Icon`; `ToDrawing` resolves through the same function.
3. Test: the same brush instance on two renders, no exception for `url(#g)`, `currentColor` follows the supplied brush.

## Acceptance criteria

- No `try`/`catch` remains around paint parsing.
- The cached brush is immutable and safe to share across threads.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- Gradients and other paint servers: outside the supported SVG subset.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Is caching still needed once nothing throws? | Yes | It also removes the per-frame colour parse and allocation | `TryParse` alone |
