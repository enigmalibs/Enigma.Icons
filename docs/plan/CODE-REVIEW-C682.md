**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-c682-log-exceptions`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-C682 — [Low] Log exceptions in desktop apps

Finding **LOG-01** (Low) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

Keep the exception details that the two desktop apps currently throw away.

## Context & constraints

Locations at `2d8272e`:

- `tools/Enigma.Icons.AppIconStudio/MainWindowViewModel.cs:587-598`
- `tools/Enigma.Icons.AppIconStudio/MainWindowViewModel.cs:675-684`
- `tools/Enigma.Icons.AppIconStudio/Services/AvaloniaFolderPicker.cs:73-77`
- `samples/Enigma.Icons.Avalonia.Gallery/AvaloniaClipboardTextWriter.cs:44-50`

- SPEC §15 excludes logging to keep the packages free of dependencies. The apps already reference `Microsoft.Extensions.Hosting`, which brings `ILogger<T>`.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- Inject `ILogger<T>` into the three classes; log at `Error` with the exception as first argument.
- Status-line texts are unchanged.
- Message templates name the size count, not the user's folder.

## Steps

1. Add the loggers and the calls.
2. Test with a small recording logger that a failed export and a failed preview log the exception once.
3. Narrow the SPEC §15 statement to the packages.

## Acceptance criteria

- Each of the four catch blocks logs its exception.
- No package under `src/` gains a dependency.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- A log file or another sink.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Which level for a failed clipboard write? | `Warning` | The app recovers and the user can retry | `Error` |
| Sink? | The host's defaults | The finding is about losing the exception, not about where it goes | Adding a file sink: a new dependency |
