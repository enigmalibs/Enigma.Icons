# CODE-REVIEW-2110 — [Low] Make async app calls cancellable

**Branch:** `review/code-review-2110-cancellable-app-calls` · **Plan:** [`docs/plan/CODE-REVIEW-2110.md`](../plan/CODE-REVIEW-2110.md) · **Finding:** ASYNC-02

## Summary

An export in the studio could not be stopped: its token was always `CancellationToken.None`. *Generate* now passes
its own token, and a *Cancel* button appears while an export runs. A cancelled export says "Export cancelled." and
is not logged as an error. `IFolderPicker` and `IClipboardTextWriter` take an optional token as well.

## Files/modules touched

- created: `tests/Enigma.Icons.AppIconStudio.UnitTests/CancelExportTests.cs`
- modified: `docs/SPEC.md`
- modified: `samples/Enigma.Icons.Avalonia.Gallery/AvaloniaClipboardTextWriter.cs`
- modified: `samples/Enigma.Icons.Avalonia.Gallery/IClipboardTextWriter.cs`
- modified: `samples/Enigma.Icons.Avalonia.Gallery/MainWindowViewModel.cs`
- modified: `tests/Enigma.Icons.AppIconStudio.UnitTests/IconExporterTests.cs`
- modified: `tests/Enigma.Icons.AppIconStudio.UnitTests/MainWindowLayoutTests.cs`
- modified: `tests/Enigma.Icons.AppIconStudio.UnitTests/TestSupport/FakeFolderPicker.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/Export/IconExporter.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/MainWindow.axaml`
- modified: `tools/Enigma.Icons.AppIconStudio/MainWindowViewModel.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/OutputViewModel.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/Services/AvaloniaFolderPicker.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/Services/IFolderPicker.cs`

## Deviations & follow-ups

- Not in the plan: the exporter rendered every frame on the UI thread without a pause, so a click on *Cancel*
  would have waited until rendering was over. It now yields to the dispatcher before each frame.
- The exporter no longer passes its token to `File.WriteAllBytesAsync`, which empties the file before it looks
  at the token. A cancellation could have replaced a good icon with a truncated one. It is checked between files.
- Files written before the cancellation stay, and the status line does not count them.
- Yielding needs the UI thread, so the `IconExporter` tests that export run as `[AvaloniaFact]` now.
- `MainWindowLayoutTests` skips hidden controls, and checks the narrowest window during an export too.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 839 total, 839 passed, 0 failed, 0 skipped.
- 3 tests added: a cancel click during the first frame, an export after a cancelled one, and the button's
  visibility and fit at 900 px.
- Checked that they can fail: with `Task.Yield` the click arrives too late and the first one fails; without the
  token the first two fail.
- Not tested: the tokens in the real folder picker and clipboard writer, which need a desktop session.

## Decisions taken at build time

None beyond the plan.
