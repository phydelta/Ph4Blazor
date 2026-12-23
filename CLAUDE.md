# Ph4Blazor

Blazor component library (`Phydelta.Ph4Blazor.*`), published on nuget.org. Repository on GitHub
(`phydelta/Ph4Blazor`, use `gh`). The global workflow applies; this file only states what makes it specific or
overrides it. The code and process rules are in `docs/` (start with `docs/workflow.md`, `docs/components.md` and
`docs/render-modes.md`, which is mandatory).

## Differences from the global workflow

- **Language**: code, comments, docs, issues, commits and pull requests in English.
- **Branches**: `feature/<issue>-<description>` (without `issue-`), `fix/<issue>-...`, `chore/...` and `docs/...`
  (`docs/workflow.md`). There are no `release/*` branches: versions are published with tags on `main`.
- **Pull requests**: squash merge with the `build-and-test` and CodeQL (`Analyze (...)`) checks green and the template
  `.github/pull_request_template.md`. `Closes #N` closes the issue on merge.
- **Tests before the pull request**: `tests/Phydelta.Ph4Blazor.Tests` in full and the demo's `Http/` tests:
  `dotnet test --project tests/Phydelta.Ph4Blazor.Demo.Tests -- --filter-namespace Phydelta.Ph4Blazor.Demo.Tests.Http`.
  The Playwright E2E tests (`...Demo.Tests.E2E`, skipped by CI) only on demand or when preparing a release.
- **DEV**: the user tests on the demo in Docker Desktop (`docker-compose.yml`, `docs/docker.md`,
  http://localhost:5080). When opening each pull request, rebuild DEV with the branch (`docker compose up -d --build`
  from its worktree) and say so in the summary.
- **Releases**: nothing is published when a milestone closes unless explicitly asked. `v*` tags start the Release
  workflow, which publishes on nuget.org (Trusted Publishing) and creates the GitHub release; to mark a point without
  publishing, use the `hito/` prefix. Process in `docs/workflow.md`.

## Subagents

`blazor-developer` replaces `dev` and `blazor-tester` replaces `test`; `review` is the global one.
