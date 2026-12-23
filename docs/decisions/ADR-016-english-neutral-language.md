# ADR-016 · English as the neutral language of the internal texts

- **Status:** Accepted (2026-12-06, issue #130)
- **Modifies:** [ADR-007](ADR-007-localization.md) in the neutral language (Spanish → English); the rest (`.resx`
  resources behind `IPh4Texts`, `Ph4Culture`, text parameters) does not change.
- **Related:** [ADR-015](ADR-015-license-and-publishing.md) (packages on nuget.org), #121 (code on GitHub).

## Context

With ADR-007 the neutral culture of the `Phydelta.Ph4Blazor` assembly was Spanish (`<NeutralLanguage>es</NeutralLanguage>`,
`Ph4Texts.resx`) and English went in a satellite (`Ph4Texts.en.resx`). That was the natural choice while the only
consumer (S-Brain) was in Spanish.

Since 1.0.0 the packages are on nuget.org and the code will be published on GitHub. With Spanish as the neutral
language, an application whose culture is neither `es` nor `en` (French, German, Japanese, the invariant culture of a
container…) sees the internal component texts **in Spanish**. What is expected of a public package is that the fallback
is English.

## Decision

- `Ph4Texts.resx` now contains **English** (neutral culture, `<NeutralLanguage>en</NeutralLanguage>`) and Spanish moves
  to `Ph4Texts.es.resx` (satellite `es/Phydelta.Ph4Blazor.resources.dll`). The keys do not change.
- A culture without its own resources uses those of its parent culture and, at the end, English.
- It is published in a **minor** version (1.2.0): the API does not change; the fallback language does, and it is noted
  in the CHANGELOG.

## Consequences

- Applications in Spanish (`es`, `es-ES`, `es-MX`…): no changes in Server and Static SSR. In **WebAssembly**, Spanish now
  arrives in a satellite: Blazor loads it at startup if the application culture is `es-*` (set before `RunAsync`, as
  indicated in [localization.md](../localization.md)). With `InvariantGlobalization` in WebAssembly, or without setting
  the culture, the texts appear in English.
- Applications with other cultures or with the invariant culture: they go from seeing Spanish to seeing English.
- The tests that check the fallback language expect English; those that check Spanish texts already set the culture
  (`CulturaDePrueba`), so the CI (Alpine, invariant culture) does not change.
- The XML documentation and the guides are still in Spanish for now: the XML documentation is translated in the second
  part of #130 and the guides with #121.
