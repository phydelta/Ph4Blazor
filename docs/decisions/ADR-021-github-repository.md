# ADR-021 · Public repository on GitHub and Trusted Publishing

- **Status:** Accepted (2026-12-22, issue #121).
- **Modifies:** [ADR-015](ADR-015-license-and-publishing.md) in where the code lives and in how the packages are
  published (temporary API key → Trusted Publishing), and [ADR-004](ADR-004-packaging.md) in the distribution (there
  is no private feed any more).
- **Related:** [ADR-014](ADR-014-rebranding-ph4blazor.md) (branding rule) and the own Phoenix theme
  ([ADR-019 · own Phoenix theme](ADR-019-own-phoenix-theme.md)), which removed the last reason to keep the code private.

## Context

ADR-015 published the packages on nuget.org under the MIT license but kept the code in a private repository until the
Phoenix theme and the demo images were rewritten without material from the commercial template. That happened in
#119 (ADR-019) and #120. The packages were published with a temporary API key because nuget.org Trusted Publishing
requires the OIDC tokens of GitHub Actions.

## Decision

- The code is published on GitHub as **`phydelta/Ph4Blazor`**, public, with a **new history**: the first commit holds
  the tree of `main` at the time of the move. The private history is not published (it contains the material of the
  commercial template that was removed in #114, #119 and #120).
- GitHub becomes the **main repository**: issues, pull requests, CI and releases. The private repository is archived
  as a read-only history. Open issues are migrated to GitHub.
- **Everything is included**, the Phoenix theme too (MIT since ADR-019).
- **English** for the documentation, issues, commits and pull requests (code and comments were already in English,
  ADR-016).
- Packages are published from the `Release` workflow of GitHub Actions with **Trusted Publishing** (`NuGet/login`):
  no API key is stored. The workflow runs in the `nuget.org` environment, limited to `v*` tags.
- The packages carry `RepositoryUrl`, `PackageProjectUrl` and **SourceLink** to the GitHub repository; the audit of
  the packages (`ci/auditar-paquetes.sh`) requires it to be the only URL.
- The protection of `main` (pull requests only, squash merge, required `build-and-test` check) is configured with
  `scripts/proteger-main.sh` (GitHub CLI).

## Consequences

- Anyone can read the code, open issues and propose pull requests (`CONTRIBUTING.md`); vulnerabilities are reported
  privately (`SECURITY.md`).
- Versions published before the move (up to 1.1.0) do not carry SourceLink; from the first release on GitHub, the
  debugger can step into the source code.
- The private NuGet feed is no longer fed. Pre-1.0 versions that only existed there are not republished.
- Links to commits and issues of the private repository (in the CHANGELOG and older ADRs) do not resolve publicly;
  the issue numbers are kept as historical references.
