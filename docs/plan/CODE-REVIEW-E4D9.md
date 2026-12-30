**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-e4d9-exact-cache-eviction`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-E4D9 — [Low] Evict only the failed cache entry

Finding **EXC-03** (Low) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

Clean up only the failed cache entry, never a healthy one that replaced it.

## Context & constraints

Locations at `2d8272e`:

- `src/Enigma.Icons/SvgIconSet.cs:447`

- The entry is removed by key, so a slow second clean-up can evict a later success and break the reference-equality guarantee.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- Remove the exact key/value pair through `ICollection<KeyValuePair<...>>.Remove`, which exists on `netstandard2.0`.

## Steps

1. Change the removal and explain it in a comment.
2. Test the interleaving deterministically: two failures share an entry, a success replaces it, the late clean-up runs.

## Acceptance criteria

- The healthy instance survives a late clean-up.
- A failed parse is still retried on the next call.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- The cache's locking strategy.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| How is the race tested? | An internal clean-up method exercised directly, unless the public API allows a deterministic order | A timing-based test would be flaky | A stress loop |
