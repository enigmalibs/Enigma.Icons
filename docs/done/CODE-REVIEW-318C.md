# CODE-REVIEW-318C — [Low] Pin the host content root

**Branch:** `review/code-review-318c-host-content-root` · **Plan:** [`docs/plan/CODE-REVIEW-318C.md`](../plan/CODE-REVIEW-318C.md) · **Finding:** MVVM-01

## Summary

Both desktop apps let the host read `appsettings.json` from the working directory, which is wherever the app was
started from. The content root is now the folder of the executable.

## Files/modules touched

- modified: `docs/SPEC.md`
- modified: `samples/Enigma.Icons.Avalonia.Gallery/App.axaml.cs`
- modified: `tools/Enigma.Icons.AppIconStudio/App.axaml.cs`

## Deviations & follow-ups

- None.

## Build/test evidence

- Run baseline: see [`CODE-REVIEW-34E3`](CODE-REVIEW-34E3.md).
- `dotnet build Enigma.Icons.slnx --no-incremental`: 0 warnings, 0 errors.
- `dotnet test --solution Enigma.Icons.slnx --no-build`: 839 total, 839 passed, 0 failed, 0 skipped.
- Both real apps were started headlessly from a folder whose `appsettings.json` turns logging off. Before the
  change neither wrote a single log line; now both write their 8 startup lines and report the executable's
  folder as content root. No automated test was added.

## Decisions taken at build time

None beyond the plan.
