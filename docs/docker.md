# Development environment in Docker Desktop

Manual testing is done in **DEV**: the demo (`samples/Phydelta.Ph4Blazor.Demo` + `.Client`) in a Docker Desktop
container, with `ASPNETCORE_ENVIRONMENT=Development`.

```sh
git switch main && git pull                 # the version you want to test
docker compose up -d --build                # builds the image and starts it → http://localhost:5080
docker compose logs -f demo                 # logs
docker compose down                         # stops and removes the container
```

- Port: `5080` by default (`8080` is used by another project). To change it: `DEMO_PORT=5090 docker compose up -d`.
- Default theme: the Phoenix theme. To start with Bootstrap: `DEMO_THEME=Bootstrap docker compose up -d` (container
  variable `Demo__Theme`). The selector in the header changes it for your browser (cookie); see
  [theme.md](theme.md#choosing-the-theme-at-runtime-the-demo).
- Strict CSP: `DEMO_STRICT_CSP=true docker compose up -d` (variable `Demo__StrictCsp`) adds the recommended
  `Content-Security-Policy` with a per-request nonce; see [csp.md](csp.md#trying-it-with-the-demo).
- Image `ph4blazor-demo:dev`, container `ph4blazor-dev-demo`, Compose project `ph4blazor-dev`.
- `Dockerfile` at the root: build on `sdk:11.0-alpine` (same as CI) and runtime on `aspnet:11.0-alpine`, unprivileged
  user and *healthcheck* on `/`.
- No HTTPS inside the container (the `Failed to determine the https port for redirect` warning is normal).
- The Data Protection keys live inside the container: after recreating it, reload the page (forms opened before
  lose their antiforgery token).

Quick check after starting: `/` responds in Static SSR, and `/guia/modos-de-render` becomes interactive (the counter
goes up) first with Server and, on later visits, with WebAssembly.
