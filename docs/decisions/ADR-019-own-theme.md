# ADR-019 · Second theme written from scratch: Bootstrap with tokens plus the shared compatibility layer

- **Status:** **Superseded by [ADR-022](ADR-022-single-theme.md)** (the theme was removed after 2.0.0). Accepted on
  2026-12-19, issue #119.
- **Modified:** [ADR-004](ADR-004-packaging.md) and [ADR-015](ADR-015-license-and-publishing.md): the second theme stopped
  being private and moved to the MIT license and nuget.org.
- **Note:** condensed with ADR-022.

## Context

The second theme was compiled from the SCSS of a commercial template, whose license prevented publishing it outside a
private feed.

## Decision

1. The theme became Bootstrap 5.3 (MIT) compiled with its own prefix and design tokens, plus the shared layer
   `ph4blazor-compat.css` and a few classes of its own.
2. It kept a "same family" resemblance with the previous look: palette, typography, density and layout.
3. **Clean room.** The new SCSS was written without access to the original, from the list of classes and custom
   properties that the code used, the design values, screenshots of the demo and Bootstrap. The old SCSS was deleted
   before starting, and a script compared the new one with it.
4. The images of the template were deleted; the logo and the default avatars were our own drawings.
5. MIT license, published on nuget.org with 2.0.0.
