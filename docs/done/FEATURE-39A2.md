# FEATURE-39A2 — Stop producing symbol packages

**Branch:** `feature/feature-39a2-no-symbol-packages` · **Plan:** [`docs/plan/FEATURE-39A2.md`](../plan/FEATURE-39A2.md)

## Summary

Packing the three libraries now writes one `.nupkg` each and no `.snupkg`. The scripts in `packaging/` were not
the cause and are unchanged: each csproj set `IncludeSymbols` and `SymbolPackageFormat`, as SPEC §10.4
required. Both properties are gone, and SPEC §10.4 now forbids them.

## Files/modules touched

- modified: the csproj of the three libraries
- modified: `docs/SPEC.md` (§10.4), `docs/RELEASE.md` (§4, §5), `RELEASENOTES.md`

## Deviations & follow-ups

- `dotnet nuget push` on a `.nupkg` also uploads a `.snupkg` that lies beside it. An `artifacts/` folder packed
  before this change still holds some: pack again, or push with `--no-symbols`.
- The tag `1.1.1` predates this change, so packing from that tag still produces the `.snupkg` files.
- `pack.ps1` and `pack.bat` were not run, because this machine has no PowerShell. They run the same
  `dotnet pack` on the same three projects as `pack.sh`.

## Build/test evidence

- Run baseline, on the run branch before the change: build with 0 warnings and 0 errors, 842 of 842 tests
  passed, and `packaging/pack.sh` in a scratch clone left three `.nupkg` and three `.snupkg`.
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 842 total, 842 passed, 0 failed, 0 skipped.
- `packaging/pack.sh`, in a scratch clone: exactly three `.nupkg` files in `artifacts/`, no warning.
- `dotnet pack -c Release` on each library: no `.snupkg`.
- Each `.nupkg` against the one from before: same file list, same nuspec. Built from the same folder, the
  assemblies and XML documentation in `lib/` are byte-identical.
- No test was added: the change is in the packaging settings, and `docs/RELEASE.md` §4 checks the result.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Make the scripts fail on a `.snupkg`? | No | The csproj comments, the SPEC and the runbook already guard it | A check in both `pack.sh` and `pack.ps1` |
| Correct the plan and completion files that mention `.snupkg`? | No | They record what was true then | Rewriting history |
