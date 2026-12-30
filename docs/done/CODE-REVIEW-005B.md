# CODE-REVIEW-005B — [Low] Use C# 14 extension blocks

**Branch:** `review/code-review-005b-extension-blocks` · **Plan:** [`docs/plan/CODE-REVIEW-005B.md`](../plan/CODE-REVIEW-005B.md) · **Finding:** SOLID-07

## Summary

`IconGlyphExtensions` declared its three conversions with the legacy `this` parameter. They now sit in one C# 14
`extension(IconGlyph glyph)` block. The compiler emits the same static methods, so callers are unaffected.

## Files/modules touched

- modified: `docs/SPEC.md`
- modified: `src/Enigma.Icons.Avalonia/IconGlyphExtensions.cs`
- modified: `src/Enigma.Icons.Avalonia/README.md`

## Deviations & follow-ups

- `paramref` cannot name the receiver of an extension block (CS1734), so the three `exception` lines say
  "The glyph" instead.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 790 total, 790 passed, 0 failed, 0 skipped.
- The public members of the net8.0 and net10.0 assemblies were listed by reflection before and after:
  identical, parameter names and `[Extension]` included. The existing tests cover both call forms.

## Decisions taken at build time

None beyond the plan.
