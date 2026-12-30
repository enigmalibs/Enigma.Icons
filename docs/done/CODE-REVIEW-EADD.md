# CODE-REVIEW-EADD — [Medium] Fix studio layout at 900 px

**Branch:** `review/code-review-eadd-studio-min-width` · **Plan:** [`docs/plan/CODE-REVIEW-EADD.md`](../plan/CODE-REVIEW-EADD.md) · **Finding:** XAML-02

## Summary

At the declared minimum width of 900 px, *Browse…*, the corners slider, the second colour picker and the
1024 px box were partly or wholly outside their pane. Their rows were horizontal `StackPanel`s, which give
children unlimited width. The affected rows are now `Grid`s whose content column shrinks and wraps.

## Files/modules touched

- created: `tests/Enigma.Icons.AppIconStudio.UnitTests/MainWindowLayoutTests.cs`
- modified: `docs/SPEC.md`
- modified: `tools/Enigma.Icons.AppIconStudio/MainWindow.axaml`

## Deviations & follow-ups

- The second colour picker was also cut off, by 20 px, which the review had not listed. The two combo boxes
  went from 150 to 130 px and the gaps shrank slightly, in both rows so that their columns still line up.
- Size boxes are 10 px apart instead of 14, which keeps all seven PNG sizes on one line at 900 px.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 729 total, 729 passed, 0 failed, 0 skipped.
- 2 tests added: the real window laid out at 900 and 1180 px. At 900 px the test fails on the old markup
  (`ColorPicker by 20 px`, `Slider by 106 px`, `Button by 88 px`, `CheckBox by 9 px`) and passes on the new one.
- Checked by eye as well, on headless renderings at both widths.

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Raise `MinWidth` instead? | No | The layout was at fault, and 900 px is a sensible half-screen width |
