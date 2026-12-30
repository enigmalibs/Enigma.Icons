# CODE-REVIEW-F677 — [Low] Use ThrowIfNull in the studio

**Branch:** `review/code-review-f677-throw-if-null` · **Plan:** [`docs/plan/CODE-REVIEW-F677.md`](../plan/CODE-REVIEW-F677.md) · **Finding:** EXC-06

## Summary

The studio wrote its null checks by hand in 12 places while using `ArgumentNullException.ThrowIfNull` elsewhere.
All 12 now use `ThrowIfNull`, in the same order and with the same parameter names.

## Files/modules touched

- modified: `samples/Enigma.Icons.Avalonia.Gallery/MainWindowViewModel.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/Design/IconDesign.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/Export/ExportRequest.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/Export/ExportResult.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/Export/IcoFrame.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/Export/IcoWriter.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/Export/IconExporter.cs`

## Deviations & follow-ups

- One `new ArgumentNullException` stays in `IcoWriter`: it reports which frame of the list is null, and
  `ThrowIfNull` takes no message. The plan's out-of-scope section covers it, its grep criterion did not.
- The gallery's `MainWindowViewModel` had the same `?? throw` form and was changed too.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 836 total, 836 passed, 0 failed, 0 skipped.
- The existing guard tests pass unchanged; no test was added.

## Decisions taken at build time

None beyond the plan.
