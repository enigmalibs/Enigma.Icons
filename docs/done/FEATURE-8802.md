# FEATURE-8802 — NuGet packaging scripts

**Branch:** `feature/feature-8802-pack-scripts` · **Plan:** [`docs/plan/FEATURE-8802.md`](../plan/FEATURE-8802.md)

## Summary

`packaging/pack.sh`, `packaging/pack.ps1` and `packaging/pack.bat` clean the repository with
`git clean -dxf` and pack the three libraries in Release into `artifacts/`. They follow the scripts of
Enigma.GitClient, without its `linux/` and `windows/` folders. Every check runs before the first deletion.

## Files/modules touched

- created: `packaging/pack.sh`, `packaging/pack.ps1`, `packaging/pack.bat`
- modified: `docs/RELEASE.md` (§4), `CLAUDE.md` (Commands), `docs/SPEC.md` (§1)

## Deviations & follow-ups

- **`pack.bat` was not run**: this machine has no Windows. It has the same three lines as `buildmsi.bat`.
  `pack.ps1` was run with PowerShell 7.7.1 on Linux, not with Windows PowerShell 5.1.
- On Windows, `git clean` fails when a program holds a file under `bin/` or `obj/`, such as an open Visual
  Studio. The script then stops and says so.

## Build/test evidence

- Run baseline: see [`FEATURE-8BCE`](FEATURE-8BCE.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 1388 total, 1388 passed, 0 failed, 0 skipped.
- Each scenario ran in its own scratch clone, holding a stale package, a stale `bin/` file and an untracked
  file, with `pack.sh` and with `pack.ps1`:

| Scenario | Exit code | The three leftover files | Result |
|---|---|---|---|
| Started from `/` | 0 | deleted | the 3 packages and their `.snupkg`, nothing else |
| Started inside `artifacts/` | 0 | deleted | the same |
| One project at another version | 1 | kept | the message names both versions |
| `dotnet` not on the PATH | 1 | kept | the message says what to install |
| A copy without `.git` inside another repository | 1 | kept | not the root of a repository |
| A source file that does not compile | 1 | deleted | stops at the first library |

- PSScriptAnalyzer finds nothing in `pack.ps1` that Windows PowerShell 5.1 lacks (syntax, commands, types).
- `pack.sh` is executable, `pack.ps1` is ASCII, `pack.bat` is CRLF.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Which folder do the commands run in? | The repository root | `dotnet` reads the SDK version from the `global.json` above the current directory | The caller's folder, as the model scripts do |
| How does `pack.ps1` recognise the repository root? | By its `.git` | Windows PowerShell 5.1 turns a native command's redirected error output into a terminating error | `git rev-parse`, as in `pack.sh` |
