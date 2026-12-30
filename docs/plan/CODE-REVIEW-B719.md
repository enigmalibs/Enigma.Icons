**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-b719-default-variant-paramname`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-B719 — [Low] Fix defaultVariant ParamName

Finding **EXC-02** (Low) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

A bad `defaultVariant` must be reported under that name.

## Context & constraints

Locations at `2d8272e`:

- `src/Enigma.Icons/SvgIconSet.cs:541`
- `src/Enigma.Icons/SvgIconSet.cs:549`
- `src/Enigma.Icons/SvgIconSet.cs:558`

- `ResolveDefaultVariant` names its parameter `requested`, and `nameof` leaks it to the caller.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- Rename the helper's parameter to `defaultVariant`.

## Steps

1. Rename.
2. Assert `ParamName` in the existing tests for each throwing path.

## Acceptance criteria

- `ParamName` is `defaultVariant` on every path that rejects the argument.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- Message wording.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Pass the name in as a string? | No, rename | `nameof` then stays checked by the compiler | A `paramName` parameter |
