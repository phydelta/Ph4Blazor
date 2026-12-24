# Security policy

## Supported versions

Security fixes are released for the latest minor version of the `Phydelta.Ph4Blazor.*` packages on nuget.org.
Older versions are not patched: upgrade to the latest release.

## Reporting a vulnerability

Please **do not open a public issue** for security problems.

Report them privately through GitHub: open the repository's **Security** tab and choose
**Report a vulnerability** (GitHub private vulnerability reporting). Include:

- the affected package(s) and version(s);
- the render mode involved (Static SSR, Server, WebAssembly or Auto), if relevant;
- steps to reproduce or a minimal proof of concept;
- the impact you expect (for example, XSS, CSP bypass or information disclosure).

You should receive an answer within a few working days. Once the problem is confirmed, a fix is prepared in a
private advisory and published in a new release; the advisory is then made public and credits the reporter unless
they prefer otherwise.

## How the project is protected

- CodeQL analyses the C#, JavaScript and workflow code on every pull request and weekly.
- Dependabot watches the NuGet and GitHub Actions dependencies, and secret scanning blocks pushes with secrets.
  The JavaScript libraries and the copy of Bootstrap bundled in the packages (listed in each `THIRD-PARTY-NOTICES.md`) are updated by hand: please
  report it if one of them has a known vulnerability.
- From the first release made on GitHub, packages are built by GitHub Actions and published on nuget.org with Trusted
  Publishing (no stored API key), and the ones attached to the GitHub release carry a build provenance attestation:
  `gh attestation verify <package>.nupkg --repo phydelta/Ph4Blazor`.
