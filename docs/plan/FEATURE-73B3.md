**Status:** TODO
**Type:** FEATURE
**Branch:** `feature/feature-73b3-release-1-1-0`
**Run:** feature/2026-12-30-nuget-packaging-release

# FEATURE-73B3 — Release 1.1.0

## Objective

Prepare the next release of `Enigma.Icons`, `Enigma.Icons.Phosphor` and `Enigma.Icons.Avalonia`, up to
the point where only the outward-facing commands of `docs/RELEASE.md` remain.

## Context & constraints

- **1.0.0 is published**: all three ids are on nuget.org and the tag `1.0.0` exists. `CLAUDE.md` still
  says that it never was, and that the repository has no remote.
- The version rule given for this release: a minor bump if the review left the public API unchanged, a
  major one if it changed.
- Measured with the SDK's package validation in strict mode against the published 1.0.0 packages, on
  every target framework: no public type or member was added, removed or changed. The one difference is
  the metadata type the compiler emits for the C# 14 `extension` block in `IconGlyphExtensions`; the
  static methods callers bind to are the same.
- Some behaviour did change (`stroke="currentColor"`, the size of `ToDrawingImage`, a flat folder passed
  to `SvgIconSet.FromDirectory`). `RELEASENOTES.md` already describes it under `(unreleased)`.
- The repository link in all three packages, and four links in the packed READMEs, lead to
  `github.com/josueclement/Enigma.Icons`, which answers 404. The repository is
  `github.com/enigmalibs/Enigma.Icons`.
- The XAML namespace `https://github.com/josueclement/Enigma.Icons` is an identifier in the public API,
  not a link. **It does not change.**

## Decisions

- Version **1.1.0** for the three packages.
- Correct the repository links in the csprojs, the packed READMEs and SPEC §10.5, which calls the old one
  authoritative.
- `docs/RELEASE.md` records the version rule and the command that measures the API.

## Steps

1. `<Version>` and `<PackageReleaseNotes>` in the three csprojs, and the repository links.
2. `RELEASENOTES.md`: name the three `(unreleased)` sections `v1.1.0` and complete them.
3. The what's-new callout of the root README.
4. `docs/RELEASE.md`, `CLAUDE.md` and the SPEC, where the release makes them wrong.
5. Pack in a scratch clone with `packaging/pack.sh` and inspect the packages.

## Acceptance criteria

- The three csprojs say 1.1.0, and no `(unreleased)` heading is left.
- Package validation against 1.0.0 passes for the three packages.
- Each package holds a README and `LICENSE.md`, only Phosphor holds `THIRD-PARTY-NOTICES.md`, and the
  nuspecs carry the right version, notes, links and dependencies.
- A project that references the packed 1.1.0 packages restores and builds.
- The Release build has 0 warnings and the whole suite passes in Release.

## Out of scope

- The merge to `main`, the tag, the push and `dotnet nuget push`: they are the user's.
- The XAML namespace, and the target frameworks.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Minor or major? | 1.1.0 | The public API is unchanged, which is the criterion given | 2.0.0 because of the behaviour changes: they are bug fixes, and the notes describe them |
| Drop `net8.0`, out of support since 2026-11-10? | Keep it | It would break consumers and need a major version, and its build is tested | The house set, `net10.0` alone |
| Stop producing `.snupkg` files, as the sibling libraries do? | Keep them | SPEC §10.4 asks for them, and nothing in this request does | Removing the two properties |
| Fix the dead links here? | Yes | They are package metadata, which can only change with a release | A separate item |
