# CODE-REVIEW-C682 — [Low] Log exceptions in desktop apps

**Branch:** `review/code-review-c682-log-exceptions` · **Plan:** [`docs/plan/CODE-REVIEW-C682.md`](../plan/CODE-REVIEW-C682.md) · **Finding:** LOG-01

## Summary

Four catch blocks in the two desktop apps showed at most the exception's message and dropped the rest. They now
also log the exception through `ILogger<T>`: failed preview, failed export and folder picker at `Error`, the
gallery's clipboard at `Warning`. The status-line texts are unchanged, and no package gains a dependency.

## Files/modules touched

- created: `tests/Enigma.Icons.AppIconStudio.UnitTests/FailureLoggingTests.cs`
- created: `tests/Enigma.Icons.AppIconStudio.UnitTests/TestSupport/RecordingLogger.cs`
- modified: `docs/SPEC.md`
- modified: `samples/Enigma.Icons.Avalonia.Gallery/AvaloniaClipboardTextWriter.cs`
- modified: `tests/Enigma.Icons.AppIconStudio.UnitTests/MainWindowViewModelTests.cs`
- modified: `tests/Enigma.Icons.AppIconStudio.UnitTests/TestSupport/TestStudio.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/App.axaml.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/MainWindowViewModel.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/Services/AvaloniaFolderPicker.cs`

## Deviations & follow-ups

- None.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 824 total, 824 passed, 0 failed, 0 skipped.
- 3 tests added: a failed preview and a failed export each log their exception exactly once, and a successful
  export logs nothing.
- The folder-picker and clipboard blocks are not covered by a test: both need a real desktop session to fail.

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| What identifies the failure in the message? | The icon name | The plan suggested the size count. The icon helps more, and is no more personal. The folder is not in the template, though an exception's own text may contain it |
