**Status:** TODO
**Type:** FEATURE
**Branch:** `feature/feature-39a2-no-symbol-packages`
**Run:** feature/2026-12-30-no-symbol-packages

# FEATURE-39A2 — Stop producing symbol packages

## Objective

Packing `Enigma.Icons`, `Enigma.Icons.Phosphor` and `Enigma.Icons.Avalonia` writes one `.nupkg` each and no
`.snupkg`, whether through the scripts in `packaging/` or a direct `dotnet pack`. The owner never needs them.

## Context & constraints

- The scripts are not the cause: they only run `dotnet pack`. Each library's csproj sets `IncludeSymbols` to
  `true` and `SymbolPackageFormat` to `snupkg`.
- SPEC §10.4 requires those two properties, and `docs/RELEASE.md` (§4, §5) describes the `.snupkg` files as
  expected. This item replaces that rule.
- `dotnet pack` creates no symbol package by default.
- The sibling libraries (`Enigma.Core`, `Enigma.Vim`, `Enigma.Licensing`, …) already ship the `.nupkg` alone.
- `dotnet nuget push` on a `.nupkg` also uploads the `.snupkg` beside it, so the files matter beyond clutter.
- The tag `1.1.1` exists and is pushed, so this change comes after it.

## Decisions

- Remove the two properties from the three csprojs, with a comment that says they are absent on purpose.
- Turn the SPEC §10.4 row into the opposite rule, and align `docs/RELEASE.md`.
- Announce it in `RELEASENOTES.md` under `(unreleased)`, as `CLAUDE.md` asks for a change after 1.1.1.

## Steps

1. The three csprojs.
2. `docs/SPEC.md` §10.4.
3. `docs/RELEASE.md` §4 and §5.
4. `RELEASENOTES.md`: an `(unreleased)` section for each package.
5. Run `packaging/pack.sh` in a scratch clone, before and after, and compare the packages.

## Acceptance criteria

- `packaging/pack.sh` leaves exactly three `.nupkg` files in `artifacts/`.
- `dotnet pack -c Release` on each library creates no `.snupkg`.
- Each `.nupkg` holds the same files as before the change, and its nuspec differs in nothing but the commit.
- No csproj, props file, script or live document (SPEC, runbook) still asks for a symbol package.
- The build has 0 warnings and the whole suite passes.

## Out of scope

- The scripts in `packaging/`: nothing in them is wrong.
- The `*.snupkg` line of `.gitignore`: harmless, and the file is a copy of the house one.
- Symbol packages already published, and the version number of the next release.
- The older plan and completion files, which record what was true then.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Fix the projects or the scripts? | The projects | It is the cause, and it covers a direct `dotnet pack` | `-p:IncludeSymbols=false` or deleting the files in the scripts: the setting would stay wrong |
| Set `IncludeSymbols` to `false` explicitly? | No, remove it | `false` is the default, and the siblings do the same | An explicit `false` in `Directory.Build.props` |
| Ship the PDB inside the `.nupkg` or the DLL? | No | The owner needs no symbols, and no sibling does it | `DebugType=embedded`, which would enlarge the assemblies |
| Raise the version? | No | The next release picks its number (`docs/RELEASE.md` §1) | 1.1.2 now |
| Mention it in the release notes? | Yes | Consumers lose symbols on nuget.org's symbol server | Saying nothing |
