# ADR-006 · Carousels and galleries: native Carousel and Lightbox instead of Swiper, GLightbox and BigPicture

- **Status:** Accepted (2026-11-01, issue #18)
- **Names:** updated by [ADR-014](ADR-014-rebranding-ph4blazor.md).
- **Related:** [ADR-003](ADR-003-javascript-replacement.md) (JavaScript replacement)

## Context

The Phoenix theme template (v1.23.0) uses three libraries for carousels and galleries, all initialized by `data-*`
attributes (`swiper.js`, `glightbox.js` and `bigPicture.js`):

- **Swiper** (`[data-swiper]`): product carousels and card carousels with several slides in view (`slidesPerView` and
  `breakpoints` in `mixins/e-commerce/homepage/{BestOffers,TopDeals,TopElectronics}.pug`,
  `product-details/SimilarProducts.pug`, `travel-agency/landing/{BestPlaces,LatestPosts}.pug`,
  `hotel/HotelCompare.pug`, `room-search/RoomCard.pug`), gallery with a synchronized **thumbnail strip** (`thumb`:
  `modules/components/carousel/swiper.pug`, `apps/gallery/gallery-slider.pug`, `trip/TripGallery.pug`,
  `product-details/Details.pug`), continuous or vertical scrolling (`freeMode`, `direction: 'vertical'`, `autoplay`
  without pause in `dashboard/stock/Stat.pug`, `OptionChainTableHeader.pug`, `travel-agency/FlightMap.pug`,
  `kanban/boards.pug`), `loop`, `centeredSlides`, `grabCursor` and effects (`effect`).
- **GLightbox** (`[data-gallery]`): image and video galleries grouped by the value of the attribute (gallery apps,
  `social/Feed.pug`, chat, email, events, hotel and travel), including **PDFs in an iframe** with
  `data-width`/`data-height` (`file-manager/RecentFiles.pug`) and YouTube/Vimeo videos.
- **BigPicture** (`[data-bigpicture]`): the gallery of the landing pages (`landing-1/2/Gallery.pug`), with
  `gallery: '#image_gallery'` to go through all the images of a container.

ADR-003 asks to replace Bootstrap's JavaScript with native components and to wrap only what cannot be reproduced at a
reasonable cost. The three libraries add ~200 kB, manipulate the DOM on their own (Swiper clones slides for `loop`,
GLightbox and BigPicture create their own overlay outside the Blazor tree) and know nothing about render modes.

## Decision

1. **Native `Carousel`/`CarouselItem`** with the markup and classes of the Bootstrap 5.3 carousel (those used by
   `modules/components/carousel/bootstrap.pug` and the `Carousel.pug` mixin, including the `theme-slider` variant).
   They cover: one slide in view with sliding or fading, indicators, controls, captions, autoplay with an interval per
   slide and pause (pointer, focus, `prefers-reduced-motion` and button, WCAG 2.2.2), keyboard, touch gestures, `Wrap`
   and `@bind-ActiveIndex`. The timer uses `TimeProvider`.
2. **Native `Lightbox`/`LightboxItem`** over the `Modal` of #17 (full screen, Escape, *focus trap*, focus returned)
   with a `Carousel` inside: images and `<video>` files from a single file, counter, captions, arrows, keyboard and
   touch gestures. The thumbnails are links to the image, so without interactivity they open it in the browser.
3. **Native `Scrollspy`** (`IntersectionObserver` in `overlay.js`) instead of `bootstrap.js`.
4. The necessary JavaScript (keyboard, gestures, pause on pointer/focus/reduced motion, scroll observer) lives in
   `overlay.js` next to the rest of the overlay support; the DOM is still painted by Blazor.

**Not covered**, and why:

| Case (library) | Reason |
|---|---|
| Several slides in view, `slidesPerView`, `breakpoints`, `spaceBetween` (Swiper) | It is a scrollable list pattern rather than a carousel: with CSS (`overflow-x: auto`, `scroll-snap`, the Bootstrap grid) and a couple of buttons it is solved on the page without JS. Product carousels arrive with the dashboards (M7) and, if needed, a custom component will be added. |
| Synchronized thumbnail strip (`thumb` in Swiper) | It is composed with `Carousel @bind-ActiveIndex` and a row of buttons or thumbnails (as in the demo example); it does not deserve its own API until a page needs it. |
| `loop` with clones, `centeredSlides`, `freeMode`, `grabCursor`, `direction: 'vertical'`, `cube`/`coverflow` effects (Swiper) | Cloning nodes breaks Blazor's ownership of the DOM and duplicates content for screen readers; `Wrap` wraps around without clones. Free dragging and 3D effects have no equivalent in Bootstrap. |
| Marquees with continuous autoplay and no pause (Swiper in `Stat.pug`, `FlightMap.pug`) | They fail WCAG 2.2.2 (movement with no way to stop it); with CSS (`@keyframes`) and `prefers-reduced-motion` in the page if they are needed. |
| iframes: YouTube/Vimeo, PDF with `data-width`/`data-height` (GLightbox) | Third-party iframes need a CSP and cookie consent that the application decides; a PDF is better opened in a tab or in an own `Modal` with its `<iframe>`. `Lightbox` supports an image and a video from a single file (`LightboxMediaType`). |
| Arbitrary HTML content in the gallery, zoom and image dragging, browser full screen (GLightbox, BigPicture) | A normal `Modal` covers own content; gesture zoom is a separate component that no 1.0 page requires. |
| Grouping by attribute across the whole page (`data-gallery='x'`, BigPicture `gallery: '#image_gallery'`) | In Blazor the gallery is the `Lightbox` that wraps its `LightboxItem`s: two galleries are two `Lightbox`es. For thumbnails spread across the page, use `Lightbox.OpenAsync(indice)` from any button. |

## Consequences

- No new dependencies: Swiper, GLightbox and BigPicture are neither packaged nor loaded.
- The three components work in all render modes: in Static SSR the carousel shows the active slide without controls or
  autoplay, the scrollspy leaves the normal anchors, and the lightbox thumbnails are links to the image (see
  [render-modes.md](../render-modes.md)).
- The Phoenix theme template pages that use the uncovered cases (product carousels, thumbnail strips, marquees, PDFs
  in the gallery) will be adapted when they are ported (M7 or later) using the patterns in the table.
- If a 1.0 page needs any of those cases, it will be added in a new ADR that extends this one.
