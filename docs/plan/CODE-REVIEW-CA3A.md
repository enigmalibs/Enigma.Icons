**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-ca3a-stretch-none-docs`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-CA3A — [Low] Document Stretch=None overflow

Finding **STYLE-04** (Low) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

Tell readers and package users that `Stretch="None"` draws outside the control.

## Context & constraints

Locations at `2d8272e`:

- `src/Enigma.Icons.Avalonia/Icon.cs:276-277`
- `src/Enigma.Icons.Avalonia/README.md:73`

- A Phosphor glyph is 256 units wide, so `None` paints over its neighbours. The gallery already works around it.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- Documentation only: correct the comment, the `Stretch` XML docs and the README.

## Steps

1. Edit the three texts and check SPEC §10 for the same claim.

## Acceptance criteria

- The README says that `None` is not clipped and names `ClipToBounds` on the parent.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- Clipping `None`: a behaviour change for published consumers that the finding does not ask for.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Clip `None` as well? | No | The finding is about documentation, and `Image` in Avalonia leaves this to the parent too | Clipping both modes |
