# Enigma.Icons — Roadmap

Single persistent registry of every tracked work item. Summary only — full details live in the
linked plan files (`docs/plan/<ID>.md`); completion records in `docs/done/<ID>.md`. The shared
build specification every plan references is `docs/reference/`-backed `docs/SPEC.md`.

Status vocabulary: `TODO`, `IN PROGRESS`, `DONE`, `ABANDONED`.
Row order is the intended build order — `/build` surfaces the topmost `TODO` first.

| ID               | Title                                                                           | Status | Plan                          |
|------------------|---------------------------------------------------------------------------------|--------|-------------------------------|
| FEATURE-21C4     | Solution scaffolding & shared config (git init main, slnx, props, root docs)    | DONE   | docs/plan/FEATURE-21C4.md     |
| FEATURE-24DD     | Enigma.Icons base library (model, SVG parser, IIconSet, SvgIconSet) + UnitTests | DONE   | docs/plan/FEATURE-24DD.md     |
| FEATURE-2DDE     | Asset generator tool + generated Phosphor resources and enum                    | DONE   | docs/plan/FEATURE-2DDE.md     |
| FEATURE-3950     | Enigma.Icons.Phosphor package + UnitTests (full-corpus integrity)               | DONE   | docs/plan/FEATURE-3950.md     |
| FEATURE-3ADD     | Enigma.Icons.Avalonia (extensions, markup extensions, Icon control) + UnitTests | DONE   | docs/plan/FEATURE-3ADD.md     |
| FEATURE-469B     | Icon gallery sample app                                                         | DONE   | docs/plan/FEATURE-469B.md     |
| FEATURE-718F     | Documentation (root + 3 packed READMEs)                                         | DONE   | docs/plan/FEATURE-718F.md     |
| FEATURE-74DC     | Release preparation & NuGet publish runbook (v1.0.0 ×3)                         | DONE   | docs/plan/FEATURE-74DC.md     |
| FEATURE-6FA1     | Enigma.Icons.Wpf renderer package — **DEFERRED post-1.0, do not build yet**     | TODO   | docs/plan/FEATURE-6FA1.md     |
| CODE-REVIEW-1FD4 | Post-1.0 review fixes (6 accepted findings, 4 phases)                           | DONE   | docs/plan/CODE-REVIEW-1FD4.md |
| - PHASE01        | [Medium] Icon.Render re-parses geometry every render pass                       | DONE   | (in CODE-REVIEW-1FD4.md)      |
| - PHASE02        | [Medium] PhosphorIconSet variant lookup diverges from the IIconSet contract     | DONE   | (in CODE-REVIEW-1FD4.md)      |
| - PHASE03        | [Low] SvgIconSet.FromDirectory follows symlinked .svg files out of its root     | DONE   | (in CODE-REVIEW-1FD4.md)      |
| - PHASE04        | [Low] Documentation and cosmetic sweep (byte count, IconNames doc, Array.Empty) | DONE   | (in CODE-REVIEW-1FD4.md)      |
| FEATURE-1608     | docs/internals.html — maintainer's how-it-works explainer                       | TODO   | docs/plan/FEATURE-1608.md     |
| FEATURE-4E1F     | App icon studio (.ico + .png generator)                                         | DONE   | docs/plan/FEATURE-4E1F.md     |
| - PHASE01        | Project scaffolding & design model                                              | DONE   | (in FEATURE-4E1F.md)          |
| - PHASE02        | Layout math & Avalonia rasterizer                                               | DONE   | (in FEATURE-4E1F.md)          |
| - PHASE03        | ICO container writer & exporter                                                 | DONE   | (in FEATURE-4E1F.md)          |
| - PHASE04        | Main window: catalog, controls, preview                                         | DONE   | (in FEATURE-4E1F.md)          |
| - PHASE05        | Output panel & Generate command                                                 | DONE   | (in FEATURE-4E1F.md)          |
| - PHASE06        | Documentation (SPEC §18, READMEs, CLAUDE.md)                                    | DONE   | (in FEATURE-4E1F.md)          |
| FEATURE-0DD4     | Reset button in the app icon studio                                             | DONE   | docs/plan/FEATURE-0DD4.md     |
| CODE-REVIEW-34E3 | [High] Render currentColor strokes                                              | DONE   | docs/plan/CODE-REVIEW-34E3.md |
| CODE-REVIEW-44E1 | [High] Keep view box in drawing images                                          | DONE   | docs/plan/CODE-REVIEW-44E1.md |
| CODE-REVIEW-522A | [Medium] Apply the parsed fill rule                                             | DONE   | docs/plan/CODE-REVIEW-522A.md |
| CODE-REVIEW-14ED | [Medium] Scale strokes with transforms                                          | DONE   | docs/plan/CODE-REVIEW-14ED.md |
| CODE-REVIEW-6E4D | [Medium] Reject folders without icons                                           | DONE   | docs/plan/CODE-REVIEW-6E4D.md |
| CODE-REVIEW-09C1 | [Medium] Split the studio ViewModel                                             | DONE   | docs/plan/CODE-REVIEW-09C1.md |
| CODE-REVIEW-959A | [Medium] Probe folders off the UI thread                                        | DONE   | docs/plan/CODE-REVIEW-959A.md |
| CODE-REVIEW-EADD | [Medium] Fix studio layout at 900 px                                            | DONE   | docs/plan/CODE-REVIEW-EADD.md |
| CODE-REVIEW-246E | [Medium] Fix size-limit overflow                                                | DONE   | docs/plan/CODE-REVIEW-246E.md |
| CODE-REVIEW-52A3 | [Medium] Test the asset generator                                               | DONE   | docs/plan/CODE-REVIEW-52A3.md |
| CODE-REVIEW-005B | [Low] Use C# 14 extension blocks                                                | DONE   | docs/plan/CODE-REVIEW-005B.md |
| CODE-REVIEW-4D67 | [Low] Normalize Phosphor icon names                                             | DONE   | docs/plan/CODE-REVIEW-4D67.md |
| CODE-REVIEW-A26F | [Low] Share repeated XAML templates                                             | DONE   | docs/plan/CODE-REVIEW-A26F.md |
| CODE-REVIEW-6696 | [Low] Caption only written files                                                | DONE   | docs/plan/CODE-REVIEW-6696.md |
| CODE-REVIEW-013A | [Low] Add icons to the desktop apps                                             | DONE   | docs/plan/CODE-REVIEW-013A.md |
| CODE-REVIEW-C682 | [Low] Log exceptions in desktop apps                                            | DONE   | docs/plan/CODE-REVIEW-C682.md |
| CODE-REVIEW-B719 | [Low] Fix defaultVariant ParamName                                              | DONE   | docs/plan/CODE-REVIEW-B719.md |
| CODE-REVIEW-E4D9 | [Low] Evict only the failed cache entry                                         | DONE   | docs/plan/CODE-REVIEW-E4D9.md |
| CODE-REVIEW-473A | [Low] Resolve stroke brushes once                                               | DONE   | docs/plan/CODE-REVIEW-473A.md |
| CODE-REVIEW-84AD | [Low] Add last-resort exception handlers                                        | DONE   | docs/plan/CODE-REVIEW-84AD.md |
| CODE-REVIEW-F677 | [Low] Use ThrowIfNull in the studio                                             | DONE   | docs/plan/CODE-REVIEW-F677.md |
| CODE-REVIEW-5928 | [Low] Drop ConfigureAwait(true)                                                 | DONE   | docs/plan/CODE-REVIEW-5928.md |
| CODE-REVIEW-2110 | [Low] Make async app calls cancellable                                          | DONE   | docs/plan/CODE-REVIEW-2110.md |
| CODE-REVIEW-318C | [Low] Pin the host content root                                                 | DONE   | docs/plan/CODE-REVIEW-318C.md |
| CODE-REVIEW-61AC | [Low] Assert exact exception types                                              | DONE   | docs/plan/CODE-REVIEW-61AC.md |
| CODE-REVIEW-E514 | [Low] Document the xunit.v3 3.2.2 pin                                           | DONE   | docs/plan/CODE-REVIEW-E514.md |
| CODE-REVIEW-EE62 | [Low] Test the net8.0 builds                                                    | DONE   | docs/plan/CODE-REVIEW-EE62.md |
| CODE-REVIEW-8235 | [Low] Unify static field naming                                                 | DONE   | docs/plan/CODE-REVIEW-8235.md |
| CODE-REVIEW-C907 | [Low] Centralize ImplicitUsings                                                 | DONE   | docs/plan/CODE-REVIEW-C907.md |
| CODE-REVIEW-CA3A | [Low] Document Stretch=None overflow                                            | DONE   | docs/plan/CODE-REVIEW-CA3A.md |
| FEATURE-8BCE     | Review the NuGet package versions                                               | DONE   | docs/plan/FEATURE-8BCE.md     |
| FEATURE-8802     | NuGet packaging scripts                                                         | DONE   | docs/plan/FEATURE-8802.md     |
| FEATURE-73B3     | Release 1.1.0                                                                   | DONE   | docs/plan/FEATURE-73B3.md     |
| FEATURE-105A     | Icon for the NuGet packages                                                     | DONE   | docs/plan/FEATURE-105A.md     |
| FEATURE-6E04     | Drop the net8.0 target framework                                                | DONE   | docs/plan/FEATURE-6E04.md     |
| FEATURE-1CE2     | Release 1.1.1                                                                   | DONE   | docs/plan/FEATURE-1CE2.md     |
| FEATURE-39A2     | Stop producing symbol packages                                                  | DONE   | docs/plan/FEATURE-39A2.md     |

`FEATURE-21C4` … `FEATURE-1608` and `FEATURE-0DD4` are single-phase `FEATURE`s — no phase rows.
`CODE-REVIEW-1FD4` is multi-phase: one phase per accepted review finding, ordered highest-severity
first. `FEATURE-4E1F` is multi-phase in build order: model, rendering, export, UI, then
documentation.

> **`CODE-REVIEW-1FD4` and `FEATURE-1608` are post-1.0 items, planned 2026-07-27.** They come after
> the deferred `FEATURE-6FA1` in row order but are **buildable now** — 6FA1 is the one row `/build`
> must skip. Neither changes a package version: the review fixes fold into the **unpublished** 1.0.0
> (no git remote, nothing on nuget.org), so `RELEASENOTES.md`, `PackageReleaseNotes` and the root
> README callout stay exactly as `FEATURE-74DC` wrote them, and the stale `artifacts/*.nupkg` are
> simply re-packed at publish time per `docs/RELEASE.md`.

> **`FEATURE-6FA1` is not buildable work in this line.** It is a placeholder plan recording decisions
> already made for a future WPF sibling (SPEC §17). `/build` must **skip** it: it is not part of the
> 1.0.0 release, it holds no code, and WPF cannot be built or run on the planning machine (Linux).
> The last *buildable* item is `FEATURE-74DC`. Before 6FA1 is ever started its plan must be
> re-validated against the then-current .NET/WPF landscape.

> **`FEATURE-4E1F` is a post-1.0 item, planned 2026-09-13.** It adds two **non-packable** projects
> (`tools/Enigma.Icons.AppIconStudio` and its `.UnitTests`) and changes **nothing under `src/`**, so
> no package version, `RELEASENOTES.md` entry or `PackageReleaseNotes` moves. It is the post-1.0
> slnx growth SPEC §3.4 already anticipates, taking the solution from eight `<Project>` entries to
> ten.

> **`FEATURE-0DD4` is a post-1.0 follow-up to `FEATURE-4E1F`, planned 2026-09-13.** It touches only
> `tools/Enigma.Icons.AppIconStudio` and its test project — no new project, no new package pin,
> **nothing under `src/`**, and no package version, `RELEASENOTES.md` entry or `PackageReleaseNotes`
> moves.

## Sequencing & dependencies

1. **FEATURE-21C4** first — creates the repository, the solution, the shared build config, and the
   root docs everything else builds on. Special case: `git init -b main` *is* the branch creation,
   so this item works directly on `main` with no `feature/…` sub-branch (SPEC §16.1).
2. **FEATURE-24DD** — the framework-agnostic model, SVG parser, and icon-set abstraction. Every
   later library depends on it.
3. **FEATURE-2DDE** — the generator tool, and the generated `.dat` resources + `PhosphorIcon` enum
   it writes into `src/Enigma.Icons.Phosphor/`. Depends on 24DD for the layer model the resource
   format mirrors. The generated files are inert committed data at this point (SPEC §16 note).
4. **FEATURE-3950** — the `Enigma.Icons.Phosphor` package that embeds and serves those resources,
   plus the full-corpus integrity tests that validate the generator's output across all 9,072
   glyphs.
5. **FEATURE-3ADD** — the Avalonia rendering layer. Depends on 3950 for the strongly-typed
   `PhosphorIcon`/`PhosphorWeight` surface its markup extensions and `Icon` control expose.
6. **FEATURE-469B** — the gallery sample. Depends on 3ADD; it is the visual verification that unit
   tests cannot provide, and it produces the README screenshot material 718F uses.
7. **FEATURE-718F** — the four READMEs. Placed after the gallery so the documented API is the
   shipped API and the screenshots exist.
8. **FEATURE-74DC** — finalizes versions, release-notes bodies, `PackageReleaseNotes`, and
   `docs/RELEASE.md`, then **prints** (never runs) the pack/tag/push runbook for all three packages
   at 1.0.0.
9. **FEATURE-6FA1** — the WPF sibling, deliberately **deferred to post-1.0**. Its plan file is a
   placeholder recording the design constraints already satisfied for it (SPEC §17); it holds no
   code and is not part of the 1.0.0 release. WPF cannot be built or run on the planning machine.
10. **FEATURE-4E1F** — the app-icon studio. Depends on 3ADD and 3950 for the rendering surface and
    the Phosphor catalog it composes from, and consumes them exactly as an external consumer would.
    Independent of 1608 and 6FA1; its phases build strictly in order, since each layer (model →
    rasterizer → export → UI) is what the next one binds to.
11. **FEATURE-0DD4** — the studio's Reset button. Depends on 4E1F being complete: it hoists that
    item's scattered startup defaults into one type and adds the command that re-applies them.
    Touches no other project.

Branches are cut from `HEAD` at `/build` time as `feature/<id-lowercased>-<slug>` (each plan's
header carries the exact name), except FEATURE-21C4 (see 1 above).

## Reference material

`docs/` is self-contained: the solution can be rebuilt from A to Z with nothing but this directory.

| Path | What it is |
|---|---|
| `docs/SPEC.md` | The master build specification. Authoritative over any plan file. |
| `docs/reference/config/{gitignore,gitattributes,editorconfig}` | Byte-identical snapshots of the house root config files, copied from `/home/jo/Dev/Enigma.Core`. |
| `docs/reference/release/RELEASE.template.md` | Snapshot of the `dotnet-release` skill's runbook template, so FEATURE-74DC can write `docs/RELEASE.md` without the skill. |
| `docs/reference/phosphor/phosphor-2.1.1-svgs-flat.tar.gz` | Pinned upstream artwork — 9,072 flat SVGs, 1.35 MiB, sha256 recorded in its README. |
| `docs/reference/phosphor/LICENSE` | Phosphor Icons' MIT licence, verbatim. |
| `docs/reference/phosphor/README.md` | Snapshot provenance, layout, verification, and refresh procedure. |
