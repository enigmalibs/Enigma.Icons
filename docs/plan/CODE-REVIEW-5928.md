**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-5928-drop-configureawait-true`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-5928 — [Low] Drop ConfigureAwait(true)

Finding **ASYNC-01** (Low) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

Remove the redundant `ConfigureAwait(true)` calls from the two apps.

## Context & constraints

Locations at `2d8272e`:

- `tools/Enigma.Icons.AppIconStudio/MainWindowViewModel.cs:649`
- `tools/Enigma.Icons.AppIconStudio/MainWindowViewModel.cs:666`
- `tools/Enigma.Icons.AppIconStudio/Export/IconExporter.cs:89`
- `tools/Enigma.Icons.AppIconStudio/Export/IconExporter.cs:102`
- `tools/Enigma.Icons.AppIconStudio/Services/AvaloniaFolderPicker.cs:60`
- `tools/Enigma.Icons.AppIconStudio/Services/AvaloniaFolderPicker.cs:63`
- `samples/Enigma.Icons.Avalonia.Gallery/MainWindowViewModel.cs:310`
- `samples/Enigma.Icons.Avalonia.Gallery/AvaloniaClipboardTextWriter.cs:41`

- `true` is the default, so the calls change nothing.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- Remove all of them, including any that earlier items of this run moved.

## Steps

1. Remove the calls.
2. Check that no comment or SPEC line still refers to them.

## Acceptance criteria

- `grep` finds no `ConfigureAwait(true)` in the solution.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- Analyzer rules.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Is CA2007 on? | It is not enabled, so no suppression is needed | Checked by the zero-warning build | Adding a suppression |
