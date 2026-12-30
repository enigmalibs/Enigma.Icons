**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-eadd-studio-min-width`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-EADD — [Medium] Fix studio layout at 900 px

Finding **XAML-02** (Medium) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

Every studio control must be reachable at the declared minimum width of 900.

## Context & constraints

Locations at `2d8272e`:

- `tools/Enigma.Icons.AppIconStudio/MainWindow.axaml:13`
- `tools/Enigma.Icons.AppIconStudio/MainWindow.axaml:246-274`
- `tools/Enigma.Icons.AppIconStudio/MainWindow.axaml:288-295`
- `tools/Enigma.Icons.AppIconStudio/MainWindow.axaml:307-322`
- `tools/Enigma.Icons.AppIconStudio/MainWindow.axaml:324-339`

- A pane offers 536 px at 900. The angle and corners row needs 704 px, *Browse…* starts at 546 px.
- A horizontal `StackPanel` measures its children with unlimited width, so the inner `WrapPanel`s never wrap.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- Rows become `Grid`s: `Auto` label column, `*` content column.
- `MinWidth` stays 900.

## Steps

1. Rework the four rows.
2. Lay the real window out headlessly at 900 px and assert that every interactive control ends inside its pane.

## Acceptance criteria

- The test fails on the old markup and passes on the new one.
- The window is unchanged in structure at its default width.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- Shared templates (XAML-03) and the caption (XAML-04).

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Raise `MinWidth` instead? | No | 900 px is a reasonable half-screen width; the layout was at fault | `MinWidth="1100"` |
| How is it verified? | A headless layout test plus a rendered screenshot | Repeatable, unlike a look by eye | Manual check only |
