**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-013a-app-icons`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-013A — [Low] Add icons to the desktop apps

Finding **XAML-05** (Low) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

Give both desktop apps their own icon.

## Context & constraints

Locations at `2d8272e`:

- `tools/Enigma.Icons.AppIconStudio/MainWindow.axaml:4-14`
- `samples/Enigma.Icons.Avalonia.Gallery/MainWindow.axaml:5-13`

- The studio exists to make these files, and Phosphor is MIT-licensed artwork already shipped in this repository.
- `.gitattributes` already treats `*.ico` as binary.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- Each app gets `Assets/app.ico`, rendered by the studio's own exporter.
- `<ApplicationIcon>` for the executable, `Icon="/Assets/app.ico"` for the window.

## Steps

1. Render the two icons with `IconExporter` from a scratch program.
2. Wire the csproj and the windows.
3. Test that the studio's icon resource loads and holds the expected frames; update SPEC §18 and the comments that say there are no assets.

## Acceptance criteria

- Both apps build with the icon embedded and start without a resource error.
- Each `.ico` holds the sizes 16 to 256.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- Icons for the NuGet packages.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Which designs? | Studio: `PaintBrush` on the default blue plate. Gallery: `SquaresFour` on a green plate | Two apps from one family that can be told apart in a taskbar | One shared icon |
| Is the art mine to choose? | Yes, as a placeholder that is easy to replace | The finding asks for generated icons; the report mentions it | Leaving the finding open |
