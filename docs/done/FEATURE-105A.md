# FEATURE-105A — Icon for the NuGet packages

**Branch:** `feature/feature-105a-package-icon` · **Plan:** [`docs/plan/FEATURE-105A.md`](../plan/FEATURE-105A.md)

## Summary

`Enigma.Icons`, `Enigma.Icons.Phosphor` and `Enigma.Icons.Avalonia` now carry the same package icon, the
128 px Enigma.Icons icon from the Branding folder. It ships with 1.1.0, which is not published yet.

## Files/modules touched

- created: `packaging/icon/enigma-icons-128.png`
- modified: the csproj of the three libraries
- modified: `RELEASENOTES.md`, `docs/RELEASE.md` (§4), `docs/SPEC.md` (§1, §10.5)

## Deviations & follow-ups

- The icon is a copy: if the Branding icon changes, copy it again.

## Build/test evidence

- Run baseline, on `feature/2026-12-30-package-icon` at `b77d412`: `dotnet build Enigma.Icons.slnx
  --no-incremental`, 0 warnings, 0 errors; `dotnet test --solution Enigma.Icons.slnx --no-build`, 1388 total,
  1388 passed, 0 failed, 0 skipped.
- After the change, the same two commands: 0 warnings, 0 errors; 1388 total, 1388 passed.
- `packaging/pack.sh`, in a scratch clone: exit code 0, no warning, three 1.1.0 packages. In each, the nuspec
  says `<icon>enigma-icons-128.png</icon>` and the file at the root has the SHA-256 of the Branding file
  (`d0f907a7…`). The script's `git clean -dxf` left the icon in place.

## Decisions taken at build time

None beyond the plan.
