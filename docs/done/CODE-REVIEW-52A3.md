# CODE-REVIEW-52A3 — [Medium] Test the asset generator

**Branch:** `review/code-review-52a3-generator-tests` · **Plan:** [`docs/plan/CODE-REVIEW-52A3.md`](../plan/CODE-REVIEW-52A3.md) · **Finding:** TEST-01

## Summary

The asset generator produces everything `Enigma.Icons.Phosphor` ships, and had no automated test. The new
`tests/Enigma.Icons.Generator.UnitTests` project runs the tool's `Main` in process on a two-icon corpus and
covers its four exit codes, every documented rejection and the `--check` comparison. The solution now holds
eleven projects.

## Files/modules touched

- created: `tests/Enigma.Icons.Generator.UnitTests/AssemblyInfo.cs`
- created: `tests/Enigma.Icons.Generator.UnitTests/CheckTests.cs`
- created: `tests/Enigma.Icons.Generator.UnitTests/Enigma.Icons.Generator.UnitTests.csproj`
- created: `tests/Enigma.Icons.Generator.UnitTests/GenerateTests.cs`
- created: `tests/Enigma.Icons.Generator.UnitTests/InputErrorTests.cs`
- created: `tests/Enigma.Icons.Generator.UnitTests/TestSupport/GeneratorSandbox.cs`
- created: `tests/Enigma.Icons.Generator.UnitTests/UsageErrorTests.cs`
- modified: `CLAUDE.md`
- modified: `Enigma.Icons.slnx`
- modified: `docs/SPEC.md`
- modified: `tools/Enigma.Icons.Generator/Enigma.Icons.Generator.csproj`

## Deviations & follow-ups

- The generator's code is unchanged apart from `InternalsVisibleTo`. The tests found no defect in it.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 790 total, 790 passed, 0 failed, 0 skipped.
- 58 tests added. To check that they can fail, the tool was broken in six ways in scratch copies (no name
  sort, opacity bound, name-set check, reported offset, writing during `--check`, view-box check). Every
  variant failed at least one test.

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| One collection or the whole assembly serial? | The whole assembly | Every test captures the console, so there is nothing left to run in parallel. `Enigma.Icons.UnitTests` does the same |
