**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-6e4d-empty-icon-folders`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-6E4D — [Medium] Reject folders without icons

Finding **SOLID-04** (Medium) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

`SvgIconSet.FromDirectory` must not turn an icon-less folder into a variant, nor return an empty set for a flat folder without saying why.

## Context & constraints

Locations at `2d8272e`:

- `src/Enigma.Icons/SvgIconSet.cs:138-162`
- `src/Enigma.Icons/SvgIconSet.cs:564`

- `FromAssembly` already rejects an empty result as "a nasty debugging trap".
- A `.git` folder sorts before `outline`, so today it can become the default variant.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- A variant is registered only when it contributes at least one icon.
- Subfolder mode, no variant found, `.svg` files in the root: `ArgumentException` for `variantsFromSubfolders`.
- A root with no `.svg` anywhere still returns an empty set: an empty user folder is a legitimate state.

## Steps

1. Register variants lazily and add the root check.
2. Test: icon-less subfolder ignored, default variant not taken from it, flat folder throws with `ParamName`, empty root still allowed, explicit `defaultVariant` naming an icon-less folder throws.
3. Update the XML docs, README error table, SPEC §6 and `RELEASENOTES.md`.

## Acceptance criteria

- All five cases are covered by tests.
- Symlink and containment behaviour from `CODE-REVIEW-1FD4` is unchanged.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- Recursive discovery.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Fall back to flat mode instead of throwing? | Throw | The caller asked for subfolders; guessing would make `Variants` depend on the folder's contents | Silent fallback |
| Throw for a completely empty root? | No | An app may point at a user folder that fills up later | Throwing: breaks a case that works today |
