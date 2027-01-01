# Bogoware.Monads — Claude Code Guide

## Build / Test

```bash
dotnet build -c Release
dotnet test
```

Targets `net10.0` and `net11.0` with C# 15. SDK pinned in `global.json`. Tests run on Microsoft.Testing.Platform.

- The public API is on record in `src/Monads/PublicAPI.*.txt`: a change is an error until it is written there
  (`dotnet format analyzers src/Monads/Monads.csproj --diagnostics RS0016 --severity warn`)
- The package is compared with the last version: accept a break with `-p:ApiCompatGenerateSuppressionFile=true`, and write it in
  the upgrade guide. At each release, move the API to `PublicAPI.Shipped.txt` and raise `PackageValidationBaselineVersion`
- `test/Net10Sdk/run.sh` uses the package, built in Release, with the .NET 10 SDK and C# 14. It is not in the solution; the GitHub
  build runs it
- Measures: `benchmarks/Monads.Benchmarks`, against the published version; the Performance page gives its figures

## Documentation Site (Astro/Starlight)

```bash
cd website && pnpm install && pnpm build   # Build docs
cd website && pnpm dev                      # Dev server on :4321
```

- Site: `website/` — Astro 7 and Starlight 0.43 on the MrBogomips site harness (`@mrbogomips/theme`,
  `@mrbogomips/components`, `@mrbogomips/seo`, private packages installed from the tarballs committed in
  `website/.local-packages/`; `website/pnpm-workspace.yaml` says how to update them); the URL, languages, mark and inks come from the
  `monads` entry of the harness's site registry
- Node 24 and pnpm 11; the build runs the harness's static checks, and
  `pnpm exec mrbogomips-seo check:browser dist --site monads` runs the browser checks
- Every C# example of the site and of the README is compiled by `test/Monads.UnitTests/Documentation/DocumentationTests.cs`, with
  what `Shop.cs` beside it declares; write `{/* not compiled: why */}` on the line before one that cannot compile
- Pages signal what a version brings with a badge (`New in 12`, `Improved in 12`)
- Home: `website/src/components/home/`, a component for each section, with the words in both languages in `text.ts`
  and `operations.ts`; everything it says is in the HTML, and `play.ts` adds the interactions
- Drawings: `website/src/components/drawing/` draws the two tracks for the home and for `RailwayDiagram.astro`, on the
  line and the diagram of the site harness
- Bilingual: English at the root, Italian under `/it/` (landing and installation translated; the other
  pages are fallbacks with a notice)
- API docs: auto-generated via `scripts/generate-api-docs.sh` (xmldoc2md → Starlight frontmatter), then
  `scripts/prepare-api-docs.js` (titles, descriptions, links, headings)
- Changelog: synced from root via `scripts/sync-readme.js`

## Branch Model

- **`rel/prod`** is the production branch
- Feature branches: `feature/*`, `fix/*`
- Docs deploy: GitHub Actions on push to `rel/prod`

## Git / PR Working Policy

- Worktree usage: enabled
- Worktree location: sibling (`../Monads-worktrees/<branch-name>/`)
- Base branch: `rel/prod`
- Recorded on: 2027-01-01

## Design Spec & Plans

- Spec: `design/specs/2026-03-20-astro-starlight-migration-design.md`
- Plan: `design/plans/2026-03-20-starlight-theme-package.md`
- Skill: `design/skills/bogoware-docs.md` (reusable for all Bogoware doc sites)

## Working documents

- `changes/<name>/` (committed): all the documents of one piece of work, while it is open; its state is in `status.md`
- `changes/archive/<YYYY-MM>-<name>/` (committed): finished work, never edited
- `website/src/content/docs/` (authoritative): the public documentation
- `design/` (committed): earlier specs and plans, kept as they are
