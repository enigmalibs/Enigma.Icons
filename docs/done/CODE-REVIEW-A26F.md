# CODE-REVIEW-A26F — [Low] Share repeated XAML templates

**Branch:** `review/code-review-a26f-shared-templates` · **Plan:** [`docs/plan/CODE-REVIEW-A26F.md`](../plan/CODE-REVIEW-A26F.md) · **Finding:** XAML-03

## Summary

The studio declared the same check-box list twice, and the gallery the same weight sample six times. Each is now
one shared template: `SizeListPanel` and `SizeOptionTemplate` in the studio window's resources, and one item
template over the gallery's existing `Weights` list.

## Files/modules touched

- modified: `samples/Enigma.Icons.Avalonia.Gallery/MainWindow.axaml`
- modified: `tools/Enigma.Icons.AppIconStudio/MainWindow.axaml`

## Deviations & follow-ups

- None.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 807 total, 807 passed, 0 failed, 0 skipped.
- Both windows were rendered headlessly before and after (studio at 900 and 1180 px, gallery at its default
  size): the images are byte-identical. Two runs of the old version gave the same bytes, so the comparison is
  meaningful.

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| A new list for the gallery samples? | No, the existing `Weights` property | It already holds the six weights in order |
