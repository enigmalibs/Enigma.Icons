**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-4d67-phosphor-name-normalization`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-4D67 — [Low] Normalize Phosphor icon names

Finding **SOLID-08** (Low) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

`PhosphorIconSet` must accept the same icon-name spellings as `SvgIconSet`, as `IIconSet` promises.

## Context & constraints

Locations at `2d8272e`:

- `src/Enigma.Icons.Phosphor/PhosphorIconSet.cs:140`
- `src/Enigma.Icons.Phosphor/PhosphorIconSet.cs:168`
- `src/Enigma.Icons.Phosphor/PhosphorIconSet.cs:178`

- `" acorn"` and `ADDRESS_BOOK` miss in Phosphor and hit in `SvgIconSet`.
- Normalizing first, as the review suggests, would allocate on every lookup, where a kebab-case name is a plain dictionary hit today. (Corrected at build time: this line used to claim it would break `LetterCircleHV`, which is not in the catalog. The normalizer handles all 1,512 names.)
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- Try the generated lookup with the raw name first, then with the name normalized by `IconNameNormalizer`.

## Steps

1. Add the second attempt to the string overload.
2. Extend `VariantParityTests` to icon names: whitespace, upper snake case, mixed separators.
3. Assert that every kebab-case and PascalCase name in the catalog still resolves.

## Acceptance criteria

- The two implementations agree on every spelling tested.
- All 1,512 enum names still resolve.
- No generated file changes.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- `PhosphorIconNames.TryParse` itself, which is generated code.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Normalize before the lookup, as recommended? | After a failed raw lookup | Keeps every name that resolves today, and costs nothing on a hit | Normalize first: regresses acronym-like names |
