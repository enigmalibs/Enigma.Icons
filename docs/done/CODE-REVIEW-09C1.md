# CODE-REVIEW-09C1 — [Medium] Split the studio ViewModel

**Branch:** `review/code-review-09c1-split-studio-viewmodel` · **Plan:** [`docs/plan/CODE-REVIEW-09C1.md`](../plan/CODE-REVIEW-09C1.md) · **Finding:** SOLID-05

## Summary

The 834-line `MainWindowViewModel` did four jobs. The icon list now lives in `IconCatalogViewModel` and the
output settings in `OutputViewModel`, each with its own `Reset`. `MainWindowViewModel` keeps the design, the
preview and *Generate*, and composes the other two. Behaviour is unchanged.

## Files/modules touched

- created: `tests/Enigma.Icons.AppIconStudio.UnitTests/IconCatalogViewModelTests.cs`
- created: `tests/Enigma.Icons.AppIconStudio.UnitTests/TestSupport/TestStudio.cs`
- created: `tools/Enigma.Icons.AppIconStudio/IconCatalogViewModel.cs`
- created: `tools/Enigma.Icons.AppIconStudio/OutputViewModel.cs`
- modified: `docs/SPEC.md`
- modified: `tests/Enigma.Icons.AppIconStudio.UnitTests/ExportUiTests.cs`
- modified: `tests/Enigma.Icons.AppIconStudio.UnitTests/MainWindowViewModelTests.cs`
- modified: `tests/Enigma.Icons.AppIconStudio.UnitTests/ResetTests.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/App.axaml.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/MainWindow.axaml`
- modified: `tools/Enigma.Icons.AppIconStudio/MainWindowViewModel.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/StudioDefaults.cs`

## Deviations & follow-ups

- The plan expected a separate `Changed` event on the output settings. It was not needed: `Blocker` is an
  observable property, so the root listens to `PropertyChanged` on both children.
- The root is still 548 lines, about half of them XML docs and nine near-identical design properties. It now
  has one subject, so it was not split further.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 719 total, 719 passed, 0 failed, 0 skipped.
- Every existing studio assertion is kept; only its access path changed (`vm.Catalog.*`, `vm.Output.*`).
- 4 tests added: the catalog on its own, its reset, its change notification, and a picked icon reaching the
  export request. Catalog tests are now plain `[Fact]`s, because that class needs no dispatcher.

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Where do the constructor calls in the tests live? | One `TestStudio` factory in `TestSupport` | Three copies of the same wiring would each need editing whenever a dependency is added |
