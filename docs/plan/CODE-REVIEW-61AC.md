**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-61ac-exact-exception-asserts`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-61AC — [Low] Assert exact exception types

Finding **TEST-02** (Low) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

The geometry-cache error test must accept only the parser's own exception.

## Context & constraints

Locations at `2d8272e`:

- `tests/Enigma.Icons.Avalonia.UnitTests/IconGeometryCacheTests.cs:76`
- `tests/Enigma.Icons.Avalonia.UnitTests/IconGeometryCacheTests.cs:79`

- `ThrowsAny<Exception>` would pass on a `NullReferenceException` in the cache.
- A scratch probe shows that Avalonia 12.1.0 raises `InvalidDataException` for malformed path data.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- `Assert.Throws<InvalidDataException>` at both places.

## Steps

1. Tighten the two assertions.
2. Search the test projects for other `ThrowsAny<Exception>` uses.

## Acceptance criteria

- No `ThrowsAny<Exception>` remains in the solution.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- Production code.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| What if Avalonia changes the type later? | The test should fail then | The exception reaches callers of `ToGeometry`, so a change matters | A broader base type |
