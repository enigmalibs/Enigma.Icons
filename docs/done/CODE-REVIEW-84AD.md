# CODE-REVIEW-84AD — [Low] Add last-resort exception handlers

**Branch:** `review/code-review-84ad-last-resort-handlers` · **Plan:** [`docs/plan/CODE-REVIEW-84AD.md`](../plan/CODE-REVIEW-84AD.md) · **Finding:** EXC-05

## Summary

Neither desktop app recorded an exception that nothing caught. Each now has an `UnhandledExceptionLogger` that
watches the UI thread, all other threads and unobserved tasks. It logs a fatal exception once at `Critical` and
lets the process end; a forgotten task is logged at `Error` and the app goes on. Before the host exists, the
exception goes to standard error.

## Files/modules touched

- created: `samples/Enigma.Icons.Avalonia.Gallery/UnhandledExceptionLogger.cs`
- created: `tests/Enigma.Icons.AppIconStudio.UnitTests/UnhandledExceptionLoggerTests.cs`
- created: `tools/Enigma.Icons.AppIconStudio/Services/UnhandledExceptionLogger.cs`
- modified: `docs/SPEC.md`
- modified: `samples/Enigma.Icons.Avalonia.Gallery/App.axaml.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/App.axaml.cs`

## Deviations & follow-ups

- It is registered at the start of `App.Initialize`, not where the host is built, so it also covers a failure to
  load the application XAML or to build the host.
- An exception in an Avalonia timer tick does not end the app: Avalonia stores it in a task nobody awaits. It is
  logged as an unobserved task, and only once the garbage collector runs.
- Follow-up, not caused by this change: the generic host intercepts Ctrl+C and SIGTERM, but nothing passes the
  request on to Avalonia, so a signal does not close either app.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 836 total, 836 passed, 0 failed, 0 skipped.
- 4 tests added: the real dispatcher (logged once and still thrown), an unobserved task, the fallback before
  there is a log, and nothing after `Dispose`.
- Both real apps were crashed headlessly in separate processes. A UI-thread and a background-thread exception
  each end the process with exit code 134 and one `crit` entry; an unobserved task gives one `fail` entry and
  exit code 0.

## Decisions taken at build time

| Question | Chosen | Why |
|---|---|---|
| Flush the log explicitly before the process dies? | No | 14 of 14 crashes kept their entry without it, and the runtime prints the exception to standard error as well |
