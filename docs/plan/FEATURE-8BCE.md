**Status:** TODO
**Type:** FEATURE
**Branch:** `feature/feature-8bce-package-versions`
**Run:** feature/2026-12-30-nuget-packaging-release

# FEATURE-8BCE — Review the NuGet package versions

## Objective

Decide, for every package the solution references, whether to update it or keep it, judged by what is
best for developers who install the libraries. Apply the result and write down the reasons.

## Context & constraints

- A `PackageReference` in a packable project becomes a **minimum version** for whoever installs the
  package. A higher minimum gives nobody anything, and an app that pins a lower version fails to restore
  (`NU1605`, an error by default). A lower one still lets every app use the newest version.
- `Enigma.Icons` and `Enigma.Icons.Phosphor` have no third-party dependency. `Enigma.Icons.Avalonia` has
  one: `Avalonia`.
- The Avalonia set moves as a unit and has one central version (SPEC §3.3), so the tests run on the
  minimum the package declares.
- Checked on nuget.org on 2026-12-30; `dotnet list package --vulnerable --include-transitive` reports
  nothing.

| Package | Current | Newest | Ships? | Decision |
|---|---|---|---|---|
| `Avalonia` and its coupled set | 12.1.0 | 12.2.2 | `Avalonia` only | keep |
| `AvaloniaUI.DiagnosticsSupport` | 2.2.3 | 2.2.3 | no | current |
| `CommunityToolkit.Mvvm` | 8.4.2 | 8.4.2 | no | current |
| `Microsoft.Extensions.Hosting` | 10.0.10 | 11.0.1 (10.0.16 in 10.x) | no | 10.0.16 |
| `xunit.v3` | 3.2.2 | 4.0.4 | no | keep (`CODE-REVIEW-E514`) |

## Decisions

- Keep `Avalonia` 12.1.0, and prove that the libraries also work on the newest one.
- Move `Microsoft.Extensions.Hosting` to the newest 10.0.x patch.
- State the rule for the Avalonia minimum where the pin is, and in SPEC §3.3.

## Steps

1. Edit `Directory.Packages.props`: the Hosting pin and the comment above the Avalonia set.
2. Update SPEC §3.3 to match.
3. In a scratch clone outside the repository, run the Avalonia tests against the **packed** libraries,
   compiled for 12.1.0, on Avalonia 12.1.6 and 12.2.2.

## Acceptance criteria

- `Directory.Packages.props` and SPEC §3.3 agree and state when the Avalonia minimum may be raised.
- The Avalonia test suite passes on 12.1.0, 12.1.6 and 12.2.2.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- `xunit.v3` 4.x, and a permanent test run against the newest Avalonia.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Raise the Avalonia minimum? | No | Apps on 12.1.x would stop restoring, among them every sibling Enigma app (12.1.1 to 12.1.6), and the libraries need nothing newer | 12.2.2; 12.1.6 |
| Lower it, for apps on 12.0.x? | No | 1.0.0 already shipped with 12.1.0 and nobody asked for less | 12.0.x |
| Run the samples and tests on a newer Avalonia than the package declares? | No | The tests would no longer cover the declared minimum, and the set has one version | `VersionOverride` in the apps |
| Hosting 11.x? | No, 10.0.16 | 11 is not an LTS release, and both apps target `net10.0` | 11.0.1; staying on 10.0.10 |
