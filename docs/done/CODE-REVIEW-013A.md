# CODE-REVIEW-013A — [Low] Add icons to the desktop apps

**Branch:** `review/code-review-013a-app-icons` · **Plan:** [`docs/plan/CODE-REVIEW-013A.md`](../plan/CODE-REVIEW-013A.md) · **Finding:** XAML-05

## Summary

Both desktop apps showed the platform's default icon, although one of them exists to make icons. Each now has an
`Assets/app.ico` rendered by the studio's own exporter, used for the executable and for the window.

## Files/modules touched

- created: `samples/Enigma.Icons.Avalonia.Gallery/Assets/app.ico`
- created: `tests/Enigma.Icons.AppIconStudio.UnitTests/AppIconTests.cs`
- created: `tools/Enigma.Icons.AppIconStudio/Assets/app.ico`
- modified: `docs/SPEC.md`
- modified: `samples/Enigma.Icons.Avalonia.Gallery/Enigma.Icons.Avalonia.Gallery.csproj`
- modified: `samples/Enigma.Icons.Avalonia.Gallery/MainWindow.axaml`
- modified: `tests/Enigma.Icons.AppIconStudio.UnitTests/TestAppBuilder.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/Enigma.Icons.AppIconStudio.csproj`
- modified: `tools/Enigma.Icons.AppIconStudio/MainWindow.axaml`

## Deviations & follow-ups

- The artwork is a placeholder choice: white `PaintBrush` on blue for the studio, white `SquaresFour` on green
  for the gallery. To change it, export another `app.ico` from the studio over the file.
- A remark in the studio's `TestAppBuilder` that no test needs templated controls had been wrong since
  `CODE-REVIEW-EADD`, and is corrected.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 821 total, 821 passed, 0 failed, 0 skipped.
- 2 tests added: the embedded studio icon holds the seven frames from 16 to 256 px, and the window has an icon.
- Both real windows load headlessly with the icon. Not checked on a real desktop's title bar or on Windows.

## Decisions taken at build time

None beyond the plan.
