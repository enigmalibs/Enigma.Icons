# CODE-REVIEW-959A — [Medium] Probe folders off the UI thread

**Branch:** `review/code-review-959a-async-folder-probe` · **Plan:** [`docs/plan/CODE-REVIEW-959A.md`](../plan/CODE-REVIEW-959A.md) · **Finding:** SOLID-06

## Summary

Typing an output folder called `Directory.Exists` twice per keystroke on the UI thread, which freezes the
window on an unreachable network share. The check now sits behind `IFolderProbe`, runs on a pool thread 250 ms
after the last keystroke, and its stored answer drives *Generate* and the hint. Other changes ask nothing.

## Files/modules touched

- created: `tests/Enigma.Icons.AppIconStudio.UnitTests/OutputFolderCheckTests.cs`
- created: `tests/Enigma.Icons.AppIconStudio.UnitTests/TestSupport/FakeFolderProbe.cs`
- created: `tests/Enigma.Icons.AppIconStudio.UnitTests/TestSupport/ManualTimeProvider.cs`
- created: `tools/Enigma.Icons.AppIconStudio/Services/FolderProbe.cs`
- created: `tools/Enigma.Icons.AppIconStudio/Services/IFolderProbe.cs`
- modified: `docs/SPEC.md`
- modified: `tests/Enigma.Icons.AppIconStudio.UnitTests/ExportUiTests.cs`
- modified: `tests/Enigma.Icons.AppIconStudio.UnitTests/MainWindowViewModelTests.cs`
- modified: `tests/Enigma.Icons.AppIconStudio.UnitTests/ResetTests.cs`
- modified: `tests/Enigma.Icons.AppIconStudio.UnitTests/TestSupport/TestStudio.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/App.axaml.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/MainWindow.axaml.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/MainWindowViewModel.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/OutputViewModel.cs`

## Deviations & follow-ups

- Added to the plan: `RecheckFolder()`, called when the window is activated and after a failed export. Before,
  any change re-asked the disk, so a folder created in a file manager was noticed at the next click. Without a
  re-check it would have stayed "does not exist" until the path was retyped.
- `IconExporter` still checks the folder once on the UI thread when *Generate* is pressed. That is one check per
  export, not per keystroke, and outside this finding.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 727 total, 727 passed, 0 failed, 0 skipped.
- 8 tests added: one check per burst of keystrokes, none for a base-name or size change, a late answer ignored,
  a dialog folder checked at once, a blank folder, a re-check without flicker, a probe that throws, and the
  real probe. None of them sleeps.

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| How is the debounce tested? | Through .NET's `TimeProvider`, with a small manual clock in the tests | Deterministic, no waiting, and no new package |
| What happens to a check that is superseded? | It is cancelled and its answer ignored | A slow share must not overwrite the answer for the path typed after it |
