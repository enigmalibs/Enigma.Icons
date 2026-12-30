**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-8235-static-field-naming`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-8235 — [Low] Unify static field naming

Finding **STYLE-02** (Low) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

One naming style for private static readonly fields, stated in `.editorconfig`.

## Context & constraints

Locations at `2d8272e`:

- `.editorconfig` and `docs/reference/config/editorconfig`
- src/Enigma.Icons (`_identity`, `_default`, `_root`, `_noVariants`)
- the 21 PascalCase fields listed in the review

- The two `.editorconfig` copies must stay byte-identical, and SPEC §3.5 cites their size.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- PascalCase for private `static readonly` fields, as 21 of 25 already are; other private fields keep `_camelCase`.

## Steps

1. Add the rule above the general private-field rule in both files.
2. Rename the four fields.
3. Update the SPEC's size and rule text.

## Acceptance criteria

- The two files are identical.
- The build stays at zero warnings and `dotnet format style --verify-no-changes` reports no naming issue for these fields.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- Raising the rule's severity.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Mutable private statics? | Unchanged (`_camelCase`) | They are state, not constants | PascalCase for every static |
