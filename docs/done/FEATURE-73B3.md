# FEATURE-73B3 — Release 1.1.0

**Branch:** `feature/feature-73b3-release-1-1-0` · **Plan:** [`docs/plan/FEATURE-73B3.md`](../plan/FEATURE-73B3.md)

## Summary

The three libraries are ready to be released as **1.1.0**: versions, package notes, `RELEASENOTES.md` and the
root README. It is a minor version because the public API is the same as in the published 1.0.0. The dead
repository links in the packages and their READMEs now lead to `github.com/enigmalibs/Enigma.Icons`; the XAML
namespace is unchanged. What remains is `docs/RELEASE.md` §2 to §6, which is the user's.

## Files/modules touched

- modified: the csproj and the README of the three libraries
- modified: `RELEASENOTES.md`, `README.md`
- modified: `docs/RELEASE.md` (§1, §3), `docs/SPEC.md` (§10.5), `CLAUDE.md`

## Deviations & follow-ups

- The links to `LICENSE.md` and `THIRD-PARTY-NOTICES.md` in the packed READMEs are now plain text: no such
  file exists beside those READMEs, and nuget.org resolves no relative link.
- `net8.0` has been out of support since 2026-11-10. Dropping it breaks consumers, so it belongs in 2.0.0.
- The packages still come with a `.snupkg`, as SPEC §10.4 asks. The sibling libraries no longer produce one.

## Build/test evidence

- Run baseline: see [`FEATURE-8BCE`](FEATURE-8BCE.md).
- `dotnet build Enigma.Icons.slnx -c Release --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx -c Release --no-build`: 1388 total, 1388 passed, 0 failed, 0 skipped.
- Public API: package validation against the published 1.0.0 passes for the three packages, on every target
  framework. In strict mode, which also reports additions, the only entries are the assembly version
  (`CP0003`) and the metadata type of the `extension` block in `IconGlyphExtensions` (`CP0001`).
- `packaging/pack.sh`, in a scratch clone: three 1.1.0 packages. Inspected in each: version, title, notes,
  links, README, `LICENSE.md`, `THIRD-PARTY-NOTICES.md` in Phosphor only. Dependencies: none · `Enigma.Icons`
  1.1.0 · `Enigma.Icons.Phosphor` 1.1.0 and `Avalonia` 12.1.0.
- The Avalonia tests on the packed 1.1.0: 190 of 190 passed on Avalonia 12.1.0, 12.1.6 and 12.2.2.
- A new project with the control and both markup extensions in XAML builds against the packed 1.1.0 on
  Avalonia 12.2.2, for net8.0 and net10.0. Pinned to Avalonia 12.0.5 it fails with `NU1605`, as SPEC §3.3 says.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Name the XAML namespace in the release notes? | Yes | The links around it change owner, and a reader could think it does too | Saying nothing |
