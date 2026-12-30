**Status:** DONE
**Type:** FEATURE
**Branch:** `feature/feature-6e04-drop-net8`
**Run:** feature/2026-12-30-drop-net8-release

# FEATURE-6E04 — Drop the net8.0 target framework

## Objective

Make `net10.0` the only modern .NET target of `Enigma.Icons`, `Enigma.Icons.Phosphor` and
`Enigma.Icons.Avalonia`.

| Package | Before | After |
|---|---|---|
| `Enigma.Icons`, `Enigma.Icons.Phosphor` | `netstandard2.0;net8.0;net10.0` | `netstandard2.0;net10.0` |
| `Enigma.Icons.Avalonia` | `net8.0;net10.0` | `net10.0` |

## Context & constraints

- .NET 8 has been out of support since 2026-11-10. The house set is `net10.0`, plus `netstandard2.0` for
  libraries.
- SPEC §7.3 forbids a builder to change the target frameworks, and `docs/RELEASE.md` wants such a change
  confirmed by the owner. **The owner asked for this one**, which settles what `CODE-REVIEW-EE62` and
  `FEATURE-73B3` had left open.
- It breaks projects on .NET 8 and .NET 9 that use `Enigma.Icons.Avalonia`: they no longer restore. The two
  lower packages still serve them, through `netstandard2.0`.
- No test runs the `netstandard2.0` builds, which .NET 8 and .NET 9 projects now get instead of `net8.0`.
- No source file has a target-framework `#if`, so no code changes.

## Steps

1. The three library csprojs: target frameworks and the comments that name them.
2. The three library test projects: `net10.0` alone, without the `net8.0` roll-forward group.
3. `docs/SPEC.md`: §0, §1, §7.3, §10, §10.4 and §12. §7.3 records the new decision and package size.
4. The root README, the three packed READMEs, `docs/RELEASE.md` §1, and the two code comments that list the
   target frameworks.
5. The plans that are not built yet, `FEATURE-1608` and `FEATURE-6FA1`.
6. `RELEASENOTES.md`: an `(unreleased)` section per package.
7. Run the tests of the two lower packages once against their `netstandard2.0` builds, in a scratch clone.

## Acceptance criteria

- No project targets `net8.0`, and no current document says that one does. What describes the past (1.0.0 and
  1.1.0 notes, reviews, finished plans, the retired package, Avalonia's own assets) is unchanged.
- The three packages hold only the target frameworks above.
- The `netstandard2.0` builds pass the tests of the two lower packages.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- The version and the package notes: `FEATURE-1CE2`.
- Dropping `netstandard2.0`, and using APIs that only `net10.0` has.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| `net10.0` is already a target: what does "replace" mean? | Remove `net8.0` | The only reading that changes something, and it gives the house set | Asking |
| Drop `netstandard2.0` as well? | No | It is why .NET Framework, .NET 8 and .NET 9 projects can still use the two lower packages | `net10.0` alone |
| Test the `netstandard2.0` builds permanently? | No, once | A test project cannot target .NET Standard; the workaround is not worth keeping for code without `#if` | A second set of test projects |
| `net8.0-windows` in the deferred WPF plan? | Replace it too | A new package would not start on an unsupported framework | Leaving SPEC §0 inconsistent |
