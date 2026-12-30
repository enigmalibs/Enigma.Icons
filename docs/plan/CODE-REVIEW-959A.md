**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-959a-async-folder-probe`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-959A — [Medium] Probe folders off the UI thread

Finding **SOLID-06** (Medium) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

Stop probing the disk on the UI thread while the user types an output folder.

## Context & constraints

Locations at `2d8272e`:

- `tools/Enigma.Icons.AppIconStudio/MainWindowViewModel.cs:622`
- `tools/Enigma.Icons.AppIconStudio/MainWindowViewModel.cs:640-644`

- `Directory.Exists` runs twice per change (hint and `CanExecute`), and can block for seconds on an unreachable share.
- Builds on the `OutputViewModel` from SOLID-05.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- `IFolderProbe.ExistsAsync(path, cancellationToken)` with an implementation that uses `Task.Run`.
- The ViewModel stores the last result. A folder change marks it unknown, restarts a 250 ms debounce and cancels the previous probe; a stale answer is dropped.
- While unknown, *Generate* is disabled and the hint reads "Checking the folder…".

## Steps

1. Add the service, its registration and a controllable test fake.
2. Make the blocker text read the stored state only.
3. Test: no probe for a base-name or size change, one probe after a burst, stale result ignored, a folder deleted before the export still reports a failure.

## Acceptance criteria

- No `Directory.Exists` call remains in a ViewModel.
- A base-name or size change triggers no probe.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- Watching the folder for later changes: the export already handles a folder that disappears.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Debounce for *Browse*? | None: probe at once | The picker returns one deliberate value | The same debounce: a needless delay |
