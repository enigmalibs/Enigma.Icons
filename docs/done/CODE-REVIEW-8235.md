# CODE-REVIEW-8235 — [Low] Unify static field naming

**Branch:** `review/code-review-8235-static-field-naming` · **Plan:** [`docs/plan/CODE-REVIEW-8235.md`](../plan/CODE-REVIEW-8235.md) · **Finding:** STYLE-02

## Summary

`.editorconfig` asked for `_camelCase` on every private field, while 21 of 25 private `static readonly` fields used
PascalCase. A new rule states the majority style for them, and the four exceptions follow it.

## Files/modules touched

- modified: `.editorconfig`
- modified: `docs/SPEC.md`
- modified: `docs/reference/config/editorconfig`
- modified: `src/Enigma.Icons/IconViewBox.cs`
- modified: `src/Enigma.Icons/Internal/Matrix2D.cs`
- modified: `src/Enigma.Icons/Internal/SvgStyleContext.cs`
- modified: `src/Enigma.Icons/SvgIconSet.cs`

## Deviations & follow-ups

- `_default`, `_identity` and `_root` only backed a property of the same name, so a rename would have clashed.
  They are gone: the three properties are get-only auto-properties with the same value.
- The house template that `.editorconfig` came from does not have this rule. Only this repository changed.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 1382 total, 1382 passed, 0 failed, 0 skipped.
- `dotnet format style --severity info --diagnostics IDE1006` with the new rule: exactly these four fields before
  the change, nothing after it. No test was added.
- `.editorconfig` and its reference copy are byte-identical (10,007 bytes).

## Decisions taken at build time

None beyond the plan.
