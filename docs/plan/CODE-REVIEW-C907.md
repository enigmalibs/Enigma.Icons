**Status:** TODO
**Type:** CODE-REVIEW
**Branch:** `review/code-review-c907-central-implicit-usings`
**Run:** review/2026-12-30-solution-review-fixes

# CODE-REVIEW-C907 — [Low] Centralize ImplicitUsings

Finding **STYLE-03** (Low) of [`docs/review/2026-12-30-solution.md`](../review/2026-12-30-solution.md).

## Objective

State `ImplicitUsings` once for the whole solution.

## Context & constraints

Locations at `2d8272e`:

- the ten project files listed in the review, plus the test project added by TEST-01
- `Directory.Build.props`

- SPEC §2 rule 2 and §3.2 ask for the property in every csproj so that it is visible; the house keeps it in `Directory.Build.props`.
- SPEC §2 applies in full: zero warnings, explicit usings, nullable, LF, XML docs on public members.

## Decisions

- Move it to `Directory.Build.props`, delete the copies, and change the SPEC and `CLAUDE.md` rule to match.

## Steps

1. Move the property.
2. Check the evaluated value of every project with `dotnet msbuild -getProperty`.

## Acceptance criteria

- Every project evaluates to `disable`.
- The property appears once in the tree.
- The solution builds with 0 warnings (`AVLN*` included) and the whole suite passes.

## Out of scope

- Other shared properties.

## Decisions taken autonomously

| Question | Chosen | Why | Alternatives rejected |
|---|---|---|---|
| Keep the SPEC's choice instead? | Move it | You asked for all issues to be fixed, and a new project now gets the rule by default | Dropping the finding |
