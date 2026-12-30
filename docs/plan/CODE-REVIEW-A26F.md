**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-a26f-shared-templates`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-A26F — [Low] Share repeated XAML templates

Finding **XAML-03** (Low) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

Declare each repeated XAML template once.

## Context & constraints

Locations at `2d8272e`:

- `tools/Enigma.Icons.AppIconStudio/MainWindow.axaml:309-321`
- `tools/Enigma.Icons.AppIconStudio/MainWindow.axaml:326-338`
- `samples/Enigma.Icons.Avalonia.Gallery/MainWindow.axaml:125-151`

- The studio's two size lists differ only in their source; the gallery's six weight samples only in the weight.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- A `SizeOption` template and a wrapping items panel in the studio window's resources.
- A list of the six weights on the gallery ViewModel, drawn by one template.

## Steps

1. Share the templates.
2. Add a gallery-side check through the build's compiled bindings; keep the studio layout test green.

## Acceptance criteria

- Each template appears once.
- 0 `AVLN*` warnings and the same visual result.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- Moving the panes to user controls.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| App-wide or window resources? | Window resources | Each template has one consumer window | `App.axaml` |
