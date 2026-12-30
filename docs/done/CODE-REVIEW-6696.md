# CODE-REVIEW-6696 — [Low] Caption only written files

**Branch:** `review/code-review-6696-export-caption` · **Plan:** [`docs/plan/CODE-REVIEW-6696.md`](../plan/CODE-REVIEW-6696.md) · **Finding:** XAML-04

## Summary

The line beside the base name always read "writes app.ico and app-256.png", whatever was ticked. It is now
`OutputViewModel.OutputCaption`, built from the ticked sizes and the base name. It takes the names from the new
`ExportFileName`, which the exporter uses too, so the two cannot disagree.

## Files/modules touched

- created: `tests/Enigma.Icons.AppIconStudio.UnitTests/OutputCaptionTests.cs`
- created: `tools/Enigma.Icons.AppIconStudio/Export/ExportFileName.cs`
- modified: `docs/SPEC.md`
- modified: `tools/Enigma.Icons.AppIconStudio/Export/IconExporter.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/MainWindow.axaml`
- modified: `tools/Enigma.Icons.AppIconStudio/OutputViewModel.cs`

## Deviations & follow-ups

- An unusable base name shows "Not a usable file name.", a case the plan had not covered.
- SPEC §3's file list now also names `IFolderProbe.cs` and `FolderProbe.cs`, missed by `CODE-REVIEW-959A`.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 819 total, 819 passed, 0 failed, 0 skipped.
- 12 tests added: the defaults, six size selections compared with the request the export would use, four base
  names, and *Reset*.

## Decisions taken at build time

None beyond the plan.
