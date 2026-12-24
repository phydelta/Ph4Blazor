# ADR-022 · The Bootstrap theme is the only one until there are new themes of our own design

- **Status:** Accepted (2026-12-24, issue #13)
- **Supersedes:** [ADR-019](ADR-019-own-theme.md). **Modifies:** [ADR-014](ADR-014-rebranding-ph4blazor.md) (naming rule).

## Context

Version 2.0.0 published two themes. The second one kept the name and the general look of the template that the library
took as a reference in its beginnings. The library needs an identity of its own, and the new theme architecture (color
schemes, #14; other design systems, #15; templates for users, #16) is easier to design without that legacy.

Renaming the theme was considered: it would have kept the look and the SCSS pipeline.

## Decision

1. The second theme is **removed**: package, SCSS pipeline, tests, demo switch and documentation.
2. `Phydelta.Ph4Blazor.Themes.Bootstrap` is the only theme for now. The next ones will have their own design and name.
3. The theme contract stays: `IStyleProvider`, neutral `p4b-*` classes and `--p4b-theme-*` variables with a `--bs-*`
   fallback (ADR-001, ADR-014).
4. The default provider does not emit classes that `Themes.Bootstrap` does not define, except documented markers.
5. **Naming rule.** The name of the removed theme does not appear in the contents or names of the versioned files.
   `ci/comprobar-marca.sh` checks it in CI, and `ci/auditar-paquetes.sh` in the packages. The only exceptions are those
   two scripts and the Font Awesome icons with that name.
6. **Indirect mentions** (#20). Neither the author nor the version of the original template is written down, and the
   code, the demo and the guides do not mention the template; `ci/comprobar-marca.sh` checks it too. The generic wording
   ("reference template", "second theme") is kept only in the decision records and in the changelog, because it
   explains why past decisions were made.

## Consequences

- Breaking change: it needs a major version. Applications that used the second theme move to `Themes.Bootstrap` and change
  their look; version 2.0.0 of the package cannot be deleted from nuget.org, only unlisted by the maintainer.
- The build no longer needs Node.js.
- With a single theme, the independence of the components from Bootstrap is only checked with test providers until
  there is another one.
