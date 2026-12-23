# Workflow

The repository is on GitHub (`phydelta/Ph4Blazor`). Issues, pull requests, CI and releases live there; issues,
commits and pull requests are written in English.

## Branches and pull requests

- `main` is **protected**: no direct push or force-push (administrators included). Everything goes in through a
  pull request with **squash merge**; the squash commit takes the title and description of the pull request.
- To merge, the branch must be up to date with `main`, the conversations resolved and these checks green:
  **`build-and-test`** (CI) and **`Analyze (C#)`**, **`Analyze (JavaScript)`** and **`Analyze (GitHub Actions)`**
  (CodeQL). No approval is required.
- Working branches: `feature/<issue>-<short-description>`, `fix/<issue>-...`, `chore/...`, `docs/...`. There are no
  `release/*` branches: versions are published with tags on `main`.
- The pull request links its issue (`Closes #N`, which closes it on merge) and fills in the template
  (`.github/pull_request_template.md`).
- Repository settings (merge style, protection of `main` and of the `v*` tags, `nuget.org` environment, security):
  `scripts/proteger-main.sh`, with the GitHub CLI (idempotent; `--remove` deletes the protection in an emergency).

## CI (`.github/workflows/ci.yml`)

It runs on every pull request and on every push to `main`, on `ubuntu-latest` inside
`mcr.microsoft.com/dotnet/sdk:11.0-alpine` with Node (for the SCSS pipeline of the Phoenix theme):

1. `ci/comprobar-marca.sh`: the ADR-014 branding rule.
2. `dotnet restore` / `build -c Release` (warnings are errors, `Directory.Build.props`).
3. `dotnet test` (Microsoft.Testing.Platform) with `.trx` results and coverlet Cobertura coverage
   (artifact `test-results`, folder `TestResults/`).
4. `dotnet pack` to check that the packages are generated (artifact `packages`).
5. `ci/auditar-paquetes.sh`: audit of the public packages (see "Publishing on nuget.org").

Steps 2–4 live in `ci/build-y-test.sh`, which can be run locally (`sh ci/build-y-test.sh`).

## Security

- **CodeQL** (`.github/workflows/codeql.yml`): static analysis of the C#, the JavaScript and the workflows, on every
  pull request, on every push to `main` and weekly. The third-party libraries copied into `wwwroot/vendor` and
  `wwwroot/lib` are excluded (`.github/codeql/codeql-config.yml`). Results: **Security** tab → *Code scanning*. The
  required checks mean that the analysis ran; the alerts are reviewed in the pull request.
- **Dependabot** (`.github/dependabot.yml`): weekly updates of NuGet, npm (SCSS pipeline of the Phoenix theme) and
  GitHub Actions, plus alerts and security updates. The vendored JavaScript libraries are not covered: they are updated
  with `scripts/actualizar-*.mjs`. `bootstrap` (npm) is excluded, because the Bootstrap theme must carry the same
  version.
- **NuGet audit**: `dotnet restore` warns about vulnerable packages and warnings are errors, so CI fails.
- **Secret scanning** with push protection, and private vulnerability reporting ([SECURITY.md](../SECURITY.md)).
- `.github/CODEOWNERS` requests the maintainer's review on the pull requests opened by others.

## Tests

- `tests/Phydelta.Ph4Blazor.Tests`: **xUnit v3 + bUnit**. The tests run on **Microsoft.Testing.Platform**
  (`global.json` → `"test": { "runner": "Microsoft.Testing.Platform" }`): `dotnet test` or
  `dotnet run --project tests/Phydelta.Ph4Blazor.Tests`. Local coverage:
  `dotnet test --coverlet --coverlet-output-format cobertura`.
- Component test classes inherit from `Ph4BlazorTestContext`, which registers `AddPh4Blazor()` and puts bUnit's
  JS interop in **strict** mode: every JS call is declared with `JSInterop.Setup*`/`SetupModule`.
- Common helpers (`ElementAssertExtensions`): `ShouldHaveClasses`, `ShouldNotHaveClasses`,
  `ShouldHaveNoDuplicateClasses` (the `Class` parameter combined with the generated classes),
  `ShouldHaveAria`, `ShouldNotHaveAria` and `ShouldHaveRole`.
- `tests/Phydelta.Ph4Blazor.Demo.Tests`: the demo in each render mode (issue #60). `Http/` with
  `WebApplicationFactory` (runs in CI) and `E2E/` with Playwright, which is skipped when there is no browser (as in
  the Alpine CI container). How to run the E2E tests locally: [render-modes.md](render-modes.md#how-it-is-verified).
- Before a pull request: `tests/Phydelta.Ph4Blazor.Tests` in full and the demo's `Http/` tests
  (`dotnet test --project tests/Phydelta.Ph4Blazor.Demo.Tests -- --filter-namespace Phydelta.Ph4Blazor.Demo.Tests.Http`).
  The E2E tests, on demand or when preparing a release.
- One test file per component (`<Component>Tests.cs`), Arrange / Act / Assert structure and
  **`Method_Scenario_Result`** names in English: `Render_WithAdditionalClass_MergesClassesWithoutReplacing`,
  `Click_Collapsed_ExpandsAndNotifiesChange`. Comments and XML documentation, also in English.

## Versioning and releases (`.github/workflows/release.yml`)

- A single version for all packages in `Directory.Build.props` (`<Version>`), SemVer.
- To publish:
  1. Pull request that bumps `<Version>` (and updates `CHANGELOG.md`) → merge. After publishing on nuget.org,
     another pull request moves `PackageValidationBaselineVersion` (`src/Directory.Build.props`) to that version: it
     is the API that cannot be broken in the following versions of the same major (a major version, such as 2.0, is
     prepared without a baseline).
  2. **Annotated** tag on `main`: `git tag -a v1.2.3 -m "release notes"` and `git push origin v1.2.3`.
     The suffixes `-alpha.N`, `-beta.N` and `-rc.N` produce a pre-release.
- To mark a point without publishing, use a tag with the `hito/` prefix (`hito/v1.2.0`): it does not start the
  Release workflow.
- The job runs in the `nuget.org` environment, which needs the **approval of the maintainer** (Actions → the Release
  run → *Review deployments*). A pushed `v*` tag cannot be moved or deleted: a mistake is fixed with a new version.
- The workflow checks that the tag matches `<Version>` and that its commit is on `main`; it builds, tests, packs and
  audits the public packages, attests their build provenance, **publishes them on nuget.org** and creates the **GitHub release** with the tag message
  as notes and the packages attached. It can be re-run without duplicating anything.
- The packages attached to the GitHub release can be verified with
  `gh attestation verify <package>.nupkg --repo phydelta/Ph4Blazor`. nuget.org adds its own signature to the packages it
  serves, so their hash is different and this command does not apply to them.

## Publishing on nuget.org (ADR-015)

- Only the packages in `ci/paquetes-publicos.txt` (explicit list).
- `ci/auditar-paquetes.sh` (CI and Release) checks each `.nupkg`/`.snupkg` in that list: MIT license in the
  `.nuspec`, the GitHub repository as the only URL, no internal addresses, no local Windows paths and no material
  from the commercial template of the Phoenix theme (`themewagon`, `phoenix-v1`, `v1.23.0`, icons replaced in #114).
  PDB paths are only normalized in a CI build (`ContinuousIntegrationBuild`): locally,
  `dotnet pack -p:ContinuousIntegrationBuild=true`.
- `ci/publicar-nugetorg.sh` audits again and runs `dotnet nuget push` (with the `.snupkg`) with `--skip-duplicate`.
- **Trusted Publishing**, without stored API keys: `NuGet/login` exchanges the workflow's OIDC token for a
  short-lived key. It needs, once:
  - on nuget.org, a Trusted Publishing policy for the repository `phydelta/Ph4Blazor`, the workflow `release.yml`
    and the environment `nuget.org`, owned by the profile that owns the packages;
  - on GitHub, the repository variable `NUGET_USER` with that profile name and the `nuget.org` environment, limited
    to `v*` tags (`scripts/proteger-main.sh` creates the environment, and the variable if `NUGET_USER` is set when
    running it).
- On nuget.org a version cannot be deleted, only hidden (*unlist*).

## Consuming the packages

The packages are installed from nuget.org with no extra configuration:
`dotnet add package Phydelta.Ph4Blazor` (see the [README](../README.md)).
