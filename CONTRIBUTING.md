# Contributing to Ph4Blazor

Thanks for your interest in Ph4Blazor. Issues and pull requests are welcome.

## Before you start

- **Bugs**: open an issue with the package version, the render mode (Static SSR, Server, WebAssembly or Auto), the
  browser and a minimal reproduction.
- **Features**: open an issue first to discuss the API before writing code. New components must work in every
  render mode, or clearly document that they need interactivity (`docs/render-modes.md`).
- **Security problems**: do not open an issue; follow [SECURITY.md](SECURITY.md).

## Building

Requirements:

- .NET SDK 11 (see `global.json`);
- Node.js and npm (the SCSS pipeline of `Phydelta.Ph4Blazor.Themes.Phoenix`).

```sh
sh ci/build-y-test.sh          # restore, build, test and pack, like CI
dotnet run --project samples/Phydelta.Ph4Blazor.Demo
```

The demo can also run in Docker (`docker compose up -d --build`, then http://localhost:5080; see `docs/docker.md`).

Tests use xUnit v3 on Microsoft.Testing.Platform, with bUnit for components:

```sh
dotnet test --project tests/Phydelta.Ph4Blazor.Tests
dotnet test --project tests/Phydelta.Ph4Blazor.Demo.Tests -- --filter-namespace Phydelta.Ph4Blazor.Demo.Tests.Http
```

The Playwright end-to-end tests (`Phydelta.Ph4Blazor.Demo.Tests.E2E`) are skipped in CI; run them locally when you
change client-side behaviour.

## Coding rules

The rules live in `docs/`; start with:

- `docs/components.md`: component conventions (parameters, `IStyleProvider`, accessibility);
- `docs/render-modes.md`: render mode compatibility (mandatory);
- `docs/styles.md` and `docs/theme.md`: styles and themes;
- `docs/decisions/`: architecture decision records (ADR).

In short:

- no theme CSS inside `Phydelta.Ph4Blazor`: classes come from `IStyleProvider`;
- XML documentation for every public API, in English;
- warnings are errors (`TreatWarningsAsErrors`);
- breaking changes to the public API need an issue first and are only released in a major version.

## Pull requests

1. Create a branch from `main`: `feature/<issue>-<description>`, `fix/<issue>-<description>`, `docs/...` or
   `chore/...`.
2. Add or update tests and, when it applies, the demo page of the component.
3. Make sure `sh ci/build-y-test.sh` passes.
4. Open the pull request against `main` and fill in the template. The **CI** and **CodeQL** checks must be green;
   pull requests are merged with squash.

Issues, commits and pull requests are written in English.

By contributing you agree that your contributions are licensed under the [MIT License](LICENSE.txt).
