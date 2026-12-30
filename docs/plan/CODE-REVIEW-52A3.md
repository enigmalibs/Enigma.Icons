**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-52a3-generator-tests`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-52A3 — [Medium] Test the asset generator

Finding **TEST-01** (Medium) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

Give the asset generator automated tests for its exit codes, its validations and `--check`.

## Context & constraints

Locations at `2d8272e`:

- `tools/Enigma.Icons.Generator/Program.cs:23`
- `tools/Enigma.Icons.Generator/CommandLine.cs:37`
- `tools/Enigma.Icons.Generator/CorpusLoader.cs:24`
- `tools/Enigma.Icons.Generator/SvgPathReader.cs:38`
- `tools/Enigma.Icons.Generator/OutputTarget.cs:91`

- All generator types are internal and the tool is a non-packable executable.
- The solution goes from ten projects to eleven; `CLAUDE.md`, SPEC §3 and the README list them.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- `tests/Enigma.Icons.Generator.UnitTests`, `net10.0`, `xunit.v3` at the pinned version, through `InternalsVisibleTo`.
- Tests run `Program.Main` in process against small fixtures written to a temporary directory.

## Steps

1. Add the project, the slnx entry and `InternalsVisibleTo`.
2. One test per exit code (0, 1, 2, 3) and one per rejected input listed in `CLAUDE.md`.
3. A generate, `--check`, alter one byte, `--check` round trip that expects 0, 0, 3 and checks the reported offset.

## Acceptance criteria

- Every documented exit code and every documented rejection has a test.
- The tests write only to their own temporary directory.
- The generator's output is unchanged: `--check` on the committed assets exits 0.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- Running the full 9,072-file corpus in the unit tests.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| In process or as a child process? | In process | Fast, debuggable, and covers the same return value | Spawning `dotnet run`: slow and dependent on the build output path |
| Console output captured how? | `Console.SetOut`/`SetError` in one non-parallel collection | Console is process-wide state | Injecting writers through every type: a refactor beyond this item |
