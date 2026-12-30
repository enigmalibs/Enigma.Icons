**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-f677-throw-if-null`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-F677 — [Low] Use ThrowIfNull in the studio

Finding **EXC-06** (Low) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

Use one idiom for null checks in the studio.

## Context & constraints

Locations at `2d8272e`:

- `tools/Enigma.Icons.AppIconStudio/Design/IconDesign.cs:57-60`
- `tools/Enigma.Icons.AppIconStudio/Export/ExportRequest.cs:44-67`
- `tools/Enigma.Icons.AppIconStudio/Export/ExportResult.cs:22-25`
- `tools/Enigma.Icons.AppIconStudio/Export/ExportResult.cs:27-30`
- `tools/Enigma.Icons.AppIconStudio/Export/IcoFrame.cs:37-40`
- `tools/Enigma.Icons.AppIconStudio/Export/IcoWriter.cs:79-82`
- `tools/Enigma.Icons.AppIconStudio/Export/IconExporter.cs:49-52`

- The studio targets `net10.0` only and already uses `ThrowIfNull` elsewhere. The packages keep the long form for `netstandard2.0`.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- `ArgumentNullException.ThrowIfNull` for every hand-written null check in the studio.

## Steps

1. Replace the blocks; keep the order of the checks.
2. Rely on the existing guard tests, which assert exception types.

## Acceptance criteria

- `grep` finds no `new ArgumentNullException` in the studio.
- Every guard test passes unchanged.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- Range and content checks that have their own messages.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Constructor null checks written as `?? throw`? | Converted too when they are plain statements | One idiom is the point of the item | Leaving them |
