# FEATURE-1CE2 — Release 1.1.1

**Branch:** `feature/feature-1ce2-release-1-1-1` · **Plan:** [`docs/plan/FEATURE-1CE2.md`](../plan/FEATURE-1CE2.md)

## Summary

The three libraries are ready to be released as **1.1.1**: versions, package notes, `RELEASENOTES.md` and the
root README. The release drops the `net8.0` builds and changes nothing else. What remains is `docs/RELEASE.md`
§2 to §6, which is the user's.

## Files/modules touched

- modified: the csproj of the three libraries
- modified: `RELEASENOTES.md`, `README.md`
- modified: `docs/RELEASE.md` (§1), `CLAUDE.md`

## Deviations & follow-ups

- **1.1.1 contains a breaking change.** `docs/RELEASE.md` and SemVer call for a major version; the owner chose
  the number. An app on .NET 8 or .NET 9 that takes `Enigma.Icons.Avalonia` with a floating version such as
  `1.1.*` stops restoring. The package notes, the release notes and the README say so.
- Package validation also reports `CP0008` on the enums, which the plan did not expect: `System.Enum`
  implements `ISpanFormattable` on .NET 8 but not in .NET Standard. It follows from the dropped target, and
  `docs/RELEASE.md` now says so.
- No dependency moved. Still held back: the Avalonia set (12.2.2 is out), `xunit.v3` 4.x and
  `Microsoft.Extensions.Hosting` 11.x, for the reasons in [`FEATURE-8BCE`](FEATURE-8BCE.md).

## Build/test evidence

- Run baseline: see [`FEATURE-6E04`](FEATURE-6E04.md).
- `dotnet build Enigma.Icons.slnx -c Release --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx -c Release --no-build`: 842 total, 842 passed, 0 failed, 0 skipped.
- Package validation against the published 1.1.0: `PKV006` for the Avalonia package, `CP0008` on the five
  enums of the other two, nothing else.
- `packaging/pack.sh`, in a scratch clone: three 1.1.1 packages. Inspected in each: target frameworks, version,
  title, notes, links, icon, README, `LICENSE.md`, `THIRD-PARTY-NOTICES.md` in Phosphor only. Dependencies:
  none · `Enigma.Icons` 1.1.1 · `Enigma.Icons.Phosphor` 1.1.1 and `Avalonia` 12.1.0.
- New projects against the packed 1.1.1:
  - `Enigma.Icons.Phosphor` on net8.0 and net9.0 loads the `netstandard2.0` builds, on net10.0 the `net10.0`
    ones, and returns a duotone glyph on all three. The first two ran on the .NET 10 runtime.
  - `Enigma.Icons.Avalonia` on net10.0, with the control and both markup extensions in XAML, builds with
    Avalonia 12.1.0 and 12.2.2. On net8.0 and net9.0 the restore fails with `NU1202`.

## Decisions taken at build time

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Rewrite the version rule in `docs/RELEASE.md`? | Extend it | The rule stands; 1.1.1 is recorded as the owner's exception | Allowing patch versions for dropped targets |
| Mention 1.1.0 in the README callout? | Yes, briefly | Both versions came out close together, and 1.1.0 may change the size of images | Naming 1.1.1 only |
