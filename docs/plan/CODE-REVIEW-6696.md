**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-6696-export-caption`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-6696 — [Low] Caption only written files

Finding **XAML-04** (Low) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

The output caption must name only the files the export will write.

## Context & constraints

Locations at `2d8272e`:

- `tools/Enigma.Icons.AppIconStudio/MainWindow.axaml:302-304`

- The text is fixed: "writes app.ico and app-256.png", whatever is ticked.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- `OutputViewModel.OutputCaption`, rebuilt whenever the base name or a tick changes.
- One PNG is named; several are summarized ("app-256.png and 2 more PNG files").

## Steps

1. Add the property and bind it.
2. Test: ICO only, PNG only, both, several PNGs, nothing ticked, changed base name.

## Acceptance criteria

- The caption agrees with `BuildExportRequest` in every tested case.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- Localization: the studio is English-only by design.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Text when nothing is ticked? | "Nothing selected." | The generate hint already says what to do | An empty line: looks broken |
