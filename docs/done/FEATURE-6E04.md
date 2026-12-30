# FEATURE-6E04 — Drop the net8.0 target framework

**Branch:** `feature/feature-6e04-drop-net8` · **Plan:** [`docs/plan/FEATURE-6E04.md`](../plan/FEATURE-6E04.md)

## Summary

`net10.0` is now the only modern .NET target. `Enigma.Icons` and `Enigma.Icons.Phosphor` keep `netstandard2.0`
beside it, and `Enigma.Icons.Avalonia` has `net10.0` alone. Projects on .NET 8 and .NET 9 can no longer use
new versions of the Avalonia package; the other two still serve them through `netstandard2.0`. No code changed.

## Files/modules touched

- modified: the csproj and the README of the three libraries, and the csprojs of their test projects
- modified: `src/Enigma.Icons/SvgParseException.cs`, `tools/Enigma.Icons.Generator/NamesRenderer.cs` (comments)
- modified: `README.md`, `RELEASENOTES.md`, `docs/RELEASE.md` (§1), `docs/SPEC.md` (§0, §1, §7.3, §10, §10.4, §12)
- modified: `docs/plan/FEATURE-1608.md`, `docs/plan/FEATURE-6FA1.md`

## Deviations & follow-ups

- No permanent test covers the `netstandard2.0` builds, which .NET 8 and .NET 9 projects now get. They pass
  today (below). Run them again when a change treats the target frameworks differently.

## Build/test evidence

- Run baseline, on `feature/2026-12-30-drop-net8-release` at `c5dad75`: `dotnet build Enigma.Icons.slnx
  --no-incremental`, 0 warnings, 0 errors; `dotnet test --solution Enigma.Icons.slnx --no-build`, 1388 total,
  1388 passed, 0 failed, 0 skipped.
- After the change, the same two commands: 0 warnings, 0 errors; 842 total, 842 passed, 0 failed, 0 skipped.
  The 546 fewer results are the tests of the three libraries (301 + 150 + 95), which ran twice before. No test
  was removed.
- In a scratch clone, with the test projects pointed at the `netstandard2.0` builds: `Enigma.Icons` 301 of 301
  and `Enigma.Icons.Phosphor` 150 of 150 passed, on the .NET 10 runtime. The target of each assembly loaded was
  checked.
- Packed in a scratch clone: `lib/` holds `net10.0` and `netstandard2.0` in the two lower packages, `net10.0`
  alone in the Avalonia one. The Phosphor package is 2,478,309 B; the published 1.1.0 is 3,724,059 B.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Name 1.1.0 in the READMEs as the last version for .NET 8 and .NET 9? | Yes, for the Avalonia package | Someone whose restore fails finds the way out there | Leaving it to the release notes |
