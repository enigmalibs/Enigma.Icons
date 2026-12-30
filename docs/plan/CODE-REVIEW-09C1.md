**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-09c1-split-studio-viewmodel`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-09C1 — [Medium] Split the studio ViewModel

Finding **SOLID-05** (Medium) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

Split the 834-line `MainWindowViewModel` so that the catalog, the output settings and the design each live in their own class.

## Context & constraints

Locations at `2d8272e`:

- `tools/Enigma.Icons.AppIconStudio/MainWindowViewModel.cs:36-834`

- The studio is not packable, so no public contract is involved.
- `StudioDefaults` stays the only source of startup values, and `Reset` keeps the output folder (`FEATURE-0DD4`).
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- `IconCatalogViewModel`: search, filtered list, highlighted row, active icon, own `Reset`.
- `OutputViewModel`: folder, base name, size lists, *Browse*, blocker text, own `Reset`.
- `MainWindowViewModel`: design controls, preview, status line, `GenerateCommand`, and a `Reset` that calls the other two.

## Steps

1. Extract the two ViewModels and register both as singletons.
2. Point the XAML bindings at `Catalog.*` and `Output.*`.
3. Move the tests to the class they exercise; keep every existing assertion.

## Acceptance criteria

- Behaviour is unchanged: every existing studio test passes with only its access path altered.
- No ViewModel owns more than one of the areas above.
- 0 `AVLN*` warnings.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- Folder probing (SOLID-06), layout (XAML-02) and templates (XAML-03).

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Where does `GenerateCommand` live? | On `MainWindowViewModel` | It needs both the live design and the output settings; the parent already sees both | On `OutputViewModel` with a design callback: a cycle or two-step initialization |
| How does the parent observe the children? | `PropertyChanged` plus one `Changed` event for output settings | No messenger dependency for two objects with the same lifetime | `WeakReferenceMessenger` |
