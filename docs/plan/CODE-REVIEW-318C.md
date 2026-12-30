**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-318c-host-content-root`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-318C — [Low] Pin the host content root

Finding **MVVM-01** (Low) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

Both apps must read configuration from their own folder, not from wherever they were started.

## Context & constraints

Locations at `2d8272e`:

- `tools/Enigma.Icons.AppIconStudio/App.axaml.cs:28`
- `samples/Enigma.Icons.Avalonia.Gallery/App.axaml.cs:25`

- Without a content root the host loads `appsettings.json` from the working directory.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- `HostApplicationBuilderSettings { ContentRootPath = AppContext.BaseDirectory }` in both apps.

## Steps

1. Pass the settings.
2. Start both apps from another directory that holds an `appsettings.json`, as a check.

## Acceptance criteria

- Both hosts report `AppContext.BaseDirectory` as their content root.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- Adding configuration files.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Pass the command-line arguments too? | No | Neither app reads configuration from arguments today | Forwarding `args` |
