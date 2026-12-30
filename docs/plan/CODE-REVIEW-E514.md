**Status:** DONE
**Type:** CODE-REVIEW
**Branch:** `review/code-review-e514-xunit-pin`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-E514 — [Low] Document the xunit.v3 3.2.2 pin

Finding **TEST-03** (Low) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

Record why the tests stay on `xunit.v3` 3.2.2 and what would allow 4.x.

## Context & constraints

Locations at `2d8272e`:

- `Directory.Packages.props:39`

- Checked on nuget.org on 2026-12-30: the newest `Avalonia.Headless.XUnit`, 12.2.2, requires `xunit.v3.extensibility.core` `[3.2.2, 4.0.0)`; `xunit.v3` itself is at 4.0.4.
- The finding itself recommends keeping the pin.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- Keep 3.2.2 in every test project.
- State the blocker and the condition that lifts it in `Directory.Packages.props` and SPEC §3.3.

## Steps

1. Update the comment and the SPEC.

## Acceptance criteria

- Both places name the version range, the date checked and the unblock condition.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- The migration to 4.x, and updating Avalonia.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Move only the non-Avalonia test projects to 4.x? | No | One central version; two xUnit generations in one solution cost more than they give | A split pin with `VersionOverride` |
| Plan the migration as a roadmap row now? | No | It cannot be built yet; the SPEC states the trigger | A blocked `TODO` row |
