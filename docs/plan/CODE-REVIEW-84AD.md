**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-84ad-last-resort-handlers`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-84AD — [Low] Add last-resort exception handlers

Finding **EXC-05** (Low) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

An unexpected exception in either desktop app must leave a trace before the app closes.

## Context & constraints

Locations at `2d8272e`:

- `tools/Enigma.Icons.AppIconStudio/Program.cs:17-18`
- `samples/Enigma.Icons.Avalonia.Gallery/Program.cs:17-18`

- LOG-01 brings loggers to both apps. An exception can also happen before the host exists.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- Register the `AppDomain`, `TaskScheduler` and dispatcher handlers once at startup.
- Log at `Critical`, then let the process end: the state is unknown. An unobserved task exception is logged at `Error` and the app continues, as the runtime itself does.
- Never set `Handled`.

## Steps

1. Add a small handler class to each app and register it where the host is built, with standard error as the fallback before that.
2. Test the studio's handler: each source logs once at the right level.

## Acceptance criteria

- All three sources are covered in both apps.
- No handler hides an exception.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- A crash dialog or crash reports.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Share the class between the two apps? | No, one small copy each | The apps share no project, and the gallery is a sample to read on its own | A shared project for one class |
