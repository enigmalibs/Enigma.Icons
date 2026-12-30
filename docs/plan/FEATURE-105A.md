**Status:** TODO
**Type:** FEATURE
**Branch:** `feature/feature-105a-package-icon`
**Run:** feature/2026-12-30-package-icon

# FEATURE-105A — Icon for the NuGet packages

## Objective

Give `Enigma.Icons`, `Enigma.Icons.Phosphor` and `Enigma.Icons.Avalonia` the same package icon, shown on
nuget.org and in package managers.

## Context & constraints

- Source: `Branding/Apps/final3/icons/png/`, beside this repository, which holds the Enigma.Icons icon from
  16 to 256 px. It is an in-house drawing, so it adds no third-party notice.
- NuGet takes a PNG or JPEG of at most 1 MB and recommends 128 × 128.
- `Enigma.Core` already does this: `packaging/icon/enigma-core-128.png`, `<PackageIcon>`, and a packed
  `None` item.
- SPEC §10.5 says that no package has an icon. This item replaces that rule.
- 1.1.0 is prepared but not published, so the icon is part of it.

## Decisions

- Copy `enigma-icons-128.png` unchanged to `packaging/icon/`, once for the three packages.
- Declare it in each library's csproj, at the root of the package.
- Keep version 1.1.0 and add the icon to its release notes.

## Steps

1. Copy the PNG.
2. Add `<PackageIcon>` and the packed item to the three csprojs.
3. Update SPEC §1 and §10.5, `docs/RELEASE.md` §4 and `RELEASENOTES.md`.
4. Pack in a scratch clone with `packaging/pack.sh` and inspect the packages.

## Acceptance criteria

- Each of the three packages names the icon in its nuspec and holds it at its root, byte for byte the
  Branding file.
- `git clean -dxf`, which the packaging scripts run, leaves the icon in place.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- The icons of the gallery and the studio, and an icon in the READMEs.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Which size? | 128 px | NuGet recommends it, and `Enigma.Core` uses it | 256 px: twice the file for a slot that never shows it; 64 px: blurred on high-density screens |
| Where does the file live? | `packaging/icon/` | The place `Enigma.Core` uses, and one copy cannot diverge | One copy per project; a link to the Branding folder, which is outside the repository |
| Declare it once in `Directory.Build.props`? | No, in each csproj | It was asked for, and the README and licence are declared there too | The shared file, which also reaches projects that are not packed |
| New version? | No, 1.1.0 | It is not published, and an icon does not touch the API | 1.1.1 |
