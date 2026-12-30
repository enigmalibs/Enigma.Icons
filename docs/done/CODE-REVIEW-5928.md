# CODE-REVIEW-5928 — [Low] Drop ConfigureAwait(true)

**Branch:** `review/code-review-5928-drop-configureawait-true` · **Plan:** [`docs/plan/CODE-REVIEW-5928.md`](../plan/CODE-REVIEW-5928.md) · **Finding:** ASYNC-01

## Summary

The two desktop apps called `ConfigureAwait(true)` in 8 places. That is the default, so the calls did nothing and
suggested a choice where there was none. All are removed; behaviour is unchanged.

## Files/modules touched

- modified: `samples/Enigma.Icons.Avalonia.Gallery/AvaloniaClipboardTextWriter.cs`
- modified: `samples/Enigma.Icons.Avalonia.Gallery/MainWindowViewModel.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/Export/IconExporter.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/MainWindowViewModel.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/OutputViewModel.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/Services/AvaloniaFolderPicker.cs`

## Deviations & follow-ups

- None.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 836 total, 836 passed, 0 failed, 0 skipped.
- `grep` finds no `ConfigureAwait` in the solution. No test was added.

## Decisions taken at build time

None beyond the plan.
