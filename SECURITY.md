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
