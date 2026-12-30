**Status:** TODO
**Type:** FEATURE
**Branch:** `feature/feature-8802-pack-scripts`
**Run:** feature/2026-12-30-nuget-packaging-release

# FEATURE-8802 — NuGet packaging scripts

## Objective

One command, on Windows or Linux, that cleans the repository and writes the NuGet packages of the three
libraries to `artifacts/` at its root.

## Context & constraints

- Model: `Enigma.GitClient/packaging` (`publish.sh`, `buildmsi.ps1`, `buildmsi.bat`), but with the
  scripts directly in `packaging/`, without `linux/` and `windows/` folders.
- `git clean -dxf` deletes every file git does not track, new files not yet added included. Whatever can
  be checked must be checked before it runs.
- The three packages release together at one version, which each csproj states (`docs/RELEASE.md`).
- `.gitattributes` checks `.sh` and `.ps1` out as LF and `.bat` as CRLF. `artifacts/` is ignored.
- Windows PowerShell 5.1 reads a script without a byte-order mark as ANSI: `pack.ps1` stays ASCII.

## Decisions

- `packaging/pack.sh`, `packaging/pack.ps1`, and `packaging/pack.bat`, which starts `pack.ps1` past the
  execution policy, as `buildmsi.bat` does.
- Before cleaning: `git` and `dotnet` are on the PATH, the folder is the root of a git repository, and the
  three `<Version>` values are the same.
- Then `git clean -dxf`, and `dotnet pack -c Release -o artifacts` for each library in dependency order.
- A failing step stops the script and its exit code is the script's.
- No prompt: the scripts say what they delete in their header, as `buildmsi.ps1` does.

## Steps

1. Write the three scripts; `pack.sh` is executable.
2. Point `docs/RELEASE.md` §4, `CLAUDE.md` and SPEC §1 at them.
3. Test them in scratch clones, never in the working repository.

## Acceptance criteria

- In a clone with leftover build output and an untracked file, `pack.sh` and `pack.ps1` remove both and
  leave exactly the three packages (with their `.snupkg`) in `artifacts/`, from any current directory.
- A version mismatch, a missing tool and a folder that is not a repository root each stop the script with
  a clear message and a non-zero exit code, before anything is deleted.
- `pack.ps1` is ASCII and uses only syntax Windows PowerShell 5.1 accepts; `pack.bat` is CRLF.
- The solution builds with 0 warnings and the whole suite passes.

## Out of scope

- Pushing to nuget.org, tagging, signing and CI.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Script name | `pack` | It runs `dotnet pack`; `publish` means something else for an app and suggests a push | `publish`; `buildnuget` |
| Ask before cleaning? | No | The request and the model scripts clean without asking, and a prompt blocks automation | A prompt; a `--yes` option |
| Run the tests in the script? | No | The runbook already does, just before | A test step |
| Pack the solution in one call? | No, each library | The list says what ships, and the order is the publishing order | `dotnet pack Enigma.Icons.slnx` |
