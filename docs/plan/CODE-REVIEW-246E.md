**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-246e-size-limit-overflow`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-246E — [Medium] Fix size-limit overflow

Finding **EXC-01** (Medium) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

`MaxDocumentBytes = int.MaxValue` must mean "no practical limit", not "every stream is empty".

## Context & constraints

Locations at `2d8272e`:

- `src/Enigma.Icons/SvgIconParser.cs:136`

- `(limit + 1) - total` overflows to a negative count, so the read loop ends before the first byte.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- Do the arithmetic in `long`. The public property stays an `int`.

## Steps

1. Fix `ReadBounded`.
2. Test a stream parse with `int.MaxValue`, and the exact-limit and limit-plus-one boundaries.

## Acceptance criteria

- The new test fails before the fix and passes after it.
- The size limit still rejects one byte too many.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- Making the limit per call: declined in `CODE-REVIEW-1FD4`.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Reject `int.MaxValue` in the setter instead? | No | It is the natural way to lift the limit, and the setter accepts it today | Throwing from the setter: a breaking change |
