# FEATURE-8BCE — Review the NuGet package versions

**Branch:** `feature/feature-8bce-package-versions` · **Plan:** [`docs/plan/FEATURE-8BCE.md`](../plan/FEATURE-8BCE.md)

## Summary

The packages the libraries ship with stay as they are. `Avalonia` 12.1.0 is a minimum for whoever installs
`Enigma.Icons.Avalonia`: a higher one would stop apps on 12.1.x from restoring and give the others nothing.
`Microsoft.Extensions.Hosting`, used by the two desktop apps only, moves from 10.0.10 to 10.0.16.
`Directory.Packages.props` and SPEC §3.3 now say when the Avalonia minimum may be raised.

## Files/modules touched

- modified: `Directory.Packages.props`
- modified: `docs/SPEC.md`

## Deviations & follow-ups

- `xunit.v3` 4.x stays blocked by `Avalonia.Headless.XUnit` (`CODE-REVIEW-E514`).
- SPEC §3.3 no longer cites the Avalonia version of the `Draw` project as a reference point: that project has
  moved on, and the new rule does not depend on it.

## Build/test evidence

- Run baseline, on `feature/2026-12-30-nuget-packaging-release` at `1a49ce1`'s tree: `dotnet build
  Enigma.Icons.slnx --no-incremental`, 0 warnings, 0 errors; `dotnet test --solution Enigma.Icons.slnx
  --no-build`, 1388 total, 1388 passed, 0 failed, 0 skipped.
- After the change, the same two commands: 0 warnings, 0 errors; 1388 total, 1388 passed.
- In scratch clones without `src/`, the Avalonia tests ran against the packed libraries, compiled for 12.1.0:
  on 12.1.6 and on 12.2.2, 190 total, 190 passed (net8.0 and net10.0 builds). The `.deps.json` files confirm
  the Avalonia version used.
- `dotnet list package --vulnerable --include-transitive`: nothing reported.

## Decisions taken at build time

None beyond the plan.
