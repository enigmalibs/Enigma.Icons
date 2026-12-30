**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-2110-cancellable-app-calls`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-2110 — [Low] Make async app calls cancellable

Finding **ASYNC-02** (Low) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

Let the user stop an export, and give the app's async interfaces a cancellation token.

## Context & constraints

Locations at `2d8272e`:

- `tools/Enigma.Icons.AppIconStudio/MainWindowViewModel.cs:665`
- `tools/Enigma.Icons.AppIconStudio/Services/IFolderPicker.cs:19`
- `samples/Enigma.Icons.Avalonia.Gallery/IClipboardTextWriter.cs:16`

- `IconExporter` already supports cancellation; its only caller passes `CancellationToken.None`.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- `GenerateCommand` supplies its token; a `CancelGenerateCommand` and a *Cancel* button, visible during an export, trigger it.
- Cancellation is reported as "Export cancelled." and is not logged as an error.
- Both interfaces take an optional token as their last parameter.

## Steps

1. Thread the token through.
2. Add the button.
3. Test: cancelling mid-export reports it, re-enables *Generate* and logs no error.

## Acceptance criteria

- No `CancellationToken.None` remains in app code.
- A cancelled export never reads as a failure.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- Deleting the files an interrupted export has already written; the status line says how many there are only if the exporter knows.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| A visible button, or only the plumbing? | A button | A token nobody can trigger does not fix the finding | Plumbing only |
