using Microsoft.AspNetCore.Components;

namespace Phydelta.Ph4Blazor;

/// <summary>
/// Minimal inline script that applies the saved theme to <c>&lt;html&gt;</c> <b>before the first paint</b>
/// (without depending on an external configuration script): <c>data-bs-theme</c>, <c>dir</c>,
/// <c>data-navigation-type</c>, <c>data-navbar-horizontal-shape</c>, <c>data-p4b-palette</c> and
/// <c>data-p4b-typography</c> (only with one chosen), and the class
/// <c>navbar-vertical-collapsed</c>. Place it in the <c>&lt;head&gt;</c> of <c>App.razor</c>, before the style sheets
/// (the <c>&lt;ThemeHead /&gt;</c> of the theme packages includes it).
/// </summary>
/// <remarks>
/// <para>It reads <c>localStorage</c> (or the cookie if there is nothing), applies the
/// <c>?theme-control=true&amp;…</c> parameters of the URL, and keeps the cookie in sync so the server can read it in the
/// prerendering. With <see cref="ColorScheme.Auto"/> it follows <c>prefers-color-scheme</c> live.</para>
/// <para>It works in Static SSR and survives Blazor's enhanced navigation: a <c>MutationObserver</c> restores
/// the attributes of <c>&lt;html&gt;</c> if the DOM sync removes them (before painting). It also gives
/// non-interactive behavior to <see cref="ThemeToggle"/>, <see cref="InputColorScheme"/>,
/// <see cref="NavbarVertical"/>, <see cref="NavbarToggler"/>, and the controls of <see cref="SettingsPanel"/> (which
/// reload the page if they change the layout), and in all modes to the dropdowns, the "More" (es: "Más") item, and
/// the scroll effects of <see cref="NavbarTop"/> and <see cref="NavbarTopMenu"/>.</para>
/// <para>Style sheets with an RTL version: a <c>&lt;link rel="stylesheet"&gt;</c> with the
/// <c>data-p4b-href-ltr</c> and <c>data-p4b-href-rtl</c> attributes (the ones the <c>&lt;ThemeHead /&gt;</c> of a theme emits)
/// switches to the URL that matches the theme's direction. On the initial load the <c>href</c> is changed before
/// painting; afterward, the new sheet loads alongside the old one and <c>dir</c> does not change until it has loaded, so it
/// never paints without styles or with the sheet for the other direction.</para>
/// <para>With a <em>Content Security Policy</em> that restricts inline scripts, pass the <see cref="Nonce"/>.</para>
/// </remarks>
public partial class ThemeInitScript : ComponentBase
{
    /// <summary>The <c>nonce</c> attribute of the script, for a <em>Content Security Policy</em>.</summary>
    [Parameter] public string? Nonce { get; set; }

    /// <summary>
    /// Attribute of a <c>&lt;link rel="stylesheet"&gt;</c> with the URL of the sheet for <c>dir="ltr"</c>. Together with
    /// <see cref="RtlHrefAttribute"/>, the script switches the sheet when the theme's direction changes.
    /// </summary>
    public const string LtrHrefAttribute = "data-p4b-href-ltr";

    /// <summary>Attribute of a <c>&lt;link rel="stylesheet"&gt;</c> with the URL of the sheet for <c>dir="rtl"</c>.</summary>
    public const string RtlHrefAttribute = "data-p4b-href-rtl";

    private RenderFragment ScriptElement => builder =>
    {
        var options = Options.Value;
        builder.OpenElement(0, "script");
        builder.AddAttribute(1, "nonce", Nonce);
        builder.AddAttribute(2, "data-key", options.ThemeStorageKey);
        builder.AddAttribute(3, "data-defaults", ThemeSettingsSerializer.Serialize(options.DefaultTheme));
        builder.AddAttribute(4, "data-palettes", Names(options.Palettes));
        builder.AddAttribute(5, "data-typographies", Names(options.Typographies));
        builder.AddMarkupContent(6, Script);
        builder.CloseElement();
    };

    // Without variants, no attribute.
    private static string? Names(IList<ThemeVariant> variants) =>
        variants.Count == 0 ? null : string.Join(' ', variants.Select(v => v.Name));

    /// <summary>
    /// Script code (constant: its hash is used for a <em>Content Security Policy</em>). The key and the
    /// default values go in the <c>data-key</c> and <c>data-defaults</c> attributes, and the names of the registered variants in
    /// <c>data-palettes</c> and <c>data-typographies</c>.
    /// </summary>
    public const string Script = """
(function () {
  if (window.ph4blazorTheme) return;
  var script = document.currentScript;
  var key = script.getAttribute('data-key');
  var defaults = script.getAttribute('data-defaults') || '';
  var keys = ['color-scheme', 'rtl', 'navigation-type', 'vertical-navbar-appearance',
    'horizontal-navbar-shape', 'horizontal-navbar-appearance', 'navbar-vertical-collapsed', 'palette', 'typography'];
  var variants = { palette: names('data-palettes'), typography: names('data-typographies') };
  var html = document.documentElement;
  var media = window.matchMedia('(prefers-color-scheme: dark)');
  var current = new URLSearchParams(defaults), wanted = {}, collapsed = false;
  // dir is applied once the stylesheets with an RTL version (link[data-p4b-href-ltr][data-p4b-href-rtl]) already
  // match targetDir: this way it never paints with a different dir and stylesheet.
  var dir = null, targetDir = 'ltr', pendingSheets = 0;
  var SHEETS = 'link[data-p4b-href-ltr][data-p4b-href-rtl]';

  function names(attribute) { return (script.getAttribute(attribute) || '').split(' ').filter(Boolean); }
  function merge(value) {
    var result = new URLSearchParams(defaults), parsed = new URLSearchParams(value || '');
    keys.forEach(function (k) { if (parsed.has(k)) result.set(k, parsed.get(k)); });
    // A palette or typography that is not registered (removed since it was saved) counts as the default one.
    for (var k in variants) if (variants[k].indexOf(result.get(k)) < 0) result.set(k, 'default');
    return result;
  }
  function readCookie() {
    var parts = document.cookie ? document.cookie.split('; ') : [];
    for (var i = 0; i < parts.length; i++) {
      var eq = parts[i].indexOf('=');
      if (parts[i].slice(0, eq) === key) return decodeURIComponent(parts[i].slice(eq + 1));
    }
    return null;
  }
  function read() {
    var value = null;
    try { value = localStorage.getItem(key); } catch (e) { }
    return value !== null ? value : readCookie();
  }
  function write(value) {
    try { localStorage.setItem(key, value); } catch (e) { }
    document.cookie = key + '=' + encodeURIComponent(value) + '; path=/; max-age=31536000; samesite=lax' +
      (location.protocol === 'https:' ? '; secure' : '');
  }
  function isDark() { return wanted['data-bs-theme'] === 'dark'; }
  function enforce() {
    for (var name in wanted) {
      if (html.getAttribute(name) === wanted[name]) continue;
      if (wanted[name] === null) html.removeAttribute(name); else html.setAttribute(name, wanted[name]);
    }
    if (dir !== null && html.getAttribute('dir') !== dir) html.setAttribute('dir', dir);
    if (html.classList.contains('navbar-vertical-collapsed') !== collapsed) html.classList.toggle('navbar-vertical-collapsed', collapsed);
  }
  // Sets the targetDir href on each stylesheet. During the initial load (before painting) it just changes the
  // href; afterwards, it inserts the new stylesheet next to the old one and removes the old one once the new one
  // has loaded (never painting without styles). dir is updated when no stylesheet is pending.
  function syncSheets() {
    var instant = document.readyState === 'loading';
    document.querySelectorAll(SHEETS).forEach(function (link) {
      if (link.p4bReplaced) return;
      var href = link.getAttribute('data-p4b-href-' + targetDir);
      if (link.getAttribute('href') === href) return;
      if (instant) { link.setAttribute('href', href); return; }
      var next = link.cloneNode(false);
      next.setAttribute('href', href);
      link.p4bReplaced = true;
      pendingSheets++;
      var loaded = function () {
        next.removeEventListener('load', loaded);
        next.removeEventListener('error', loaded);
        if (link.parentNode) link.parentNode.removeChild(link);
        pendingSheets--;
        syncSheets();
      };
      next.addEventListener('load', loaded);
      next.addEventListener('error', loaded);
      link.parentNode.insertBefore(next, link.nextSibling);
    });
    if (pendingSheets === 0 && dir !== targetDir) { dir = targetDir; enforce(); }
  }
  function syncControls() {
    var dark = String(isDark()), scheme = current.get('color-scheme');
    document.querySelectorAll('[data-p4b-theme-toggle]').forEach(function (el) {
      el.setAttribute('aria-checked', dark);
      el.querySelectorAll('[data-p4b-theme-icon]').forEach(function (icon) {
        icon.hidden = (icon.getAttribute('data-p4b-theme-icon') === 'dark') !== isDark();
      });
    });
    document.querySelectorAll('input[data-p4b-color-scheme]').forEach(function (el) { el.checked = el.value === scheme; });
    // Settings panel (SettingsPanel): radios with the value of their key and true/false checkboxes.
    document.querySelectorAll('input[data-p4b-theme-setting]').forEach(function (el) {
      var value = current.get(el.getAttribute('data-p4b-theme-setting'));
      el.checked = el.type === 'checkbox' ? value === 'true' : el.value === value;
    });
    document.querySelectorAll('[data-p4b-navbar-vertical-toggle]').forEach(function (el) {
      el.setAttribute('aria-pressed', String(collapsed));
      el.querySelectorAll('[data-p4b-collapsed-icon]').forEach(function (icon) {
        icon.hidden = (icon.getAttribute('data-p4b-collapsed-icon') === 'true') !== collapsed;
      });
    });
  }
  // Collapsibles without interactivity (side menu, NavbarToggler): toggles show on the aria-controls element.
  // data-p4b-collapse with a value: accordion (opening one closes the other collapsibles with the same value).
  function toggleCollapse(button) {
    var target = document.getElementById(button.getAttribute('aria-controls'));
    if (!target) return;
    var open = !target.classList.contains('show'), group = button.getAttribute('data-p4b-collapse');
    if (open && group) {
      document.querySelectorAll('[data-p4b-collapse]').forEach(function (other) {
        if (other === button || other.getAttribute('data-p4b-collapse') !== group) return;
        var otherTarget = document.getElementById(other.getAttribute('aria-controls'));
        if (otherTarget) otherTarget.classList.remove('show');
        other.setAttribute('aria-expanded', 'false');
      });
    }
    target.classList.toggle('show', open);
    button.setAttribute('aria-expanded', String(open));
  }
  // Top menu (NavbarTopMenu), in every render mode: dropdowns (data-p4b-nav-dropdown, the menu in aria-controls),
  // opening on hover with the horizontal bar (data-p4b-nav-hover) and "More" with what does not fit
  // (data-p4b-nav-overflow).
  var navOpenSelector = '[data-p4b-nav-dropdown][aria-expanded="true"]';
  function setNavOpen(toggle, open) {
    var menu = document.getElementById(toggle.getAttribute('aria-controls'));
    if (!menu) return;
    if (!open) menu.querySelectorAll(navOpenSelector).forEach(function (t) { setNavOpen(t, false); });
    toggle.removeAttribute('data-p4b-nav-hovered');
    toggle.classList.toggle('show', open);
    menu.classList.toggle('show', open);
    toggle.setAttribute('aria-expanded', String(open));
  }
  function closeNavSiblings(toggle) {
    var item = toggle.parentElement;
    Array.prototype.forEach.call(item.parentElement.children, function (other) {
      if (other === item) return;
      var open = other.querySelector(':scope > ' + navOpenSelector);
      if (open) setNavOpen(open, false);
    });
  }
  function closeNav(keep) {
    document.querySelectorAll(navOpenSelector).forEach(function (t) {
      if (!keep || !t.parentElement.contains(keep)) setNavOpen(t, false);
    });
  }
  function isRow(list) { return getComputedStyle(list).flexDirection.indexOf('row') === 0; }
  function outerWidth(el) {
    var style = getComputedStyle(el);
    return el.offsetWidth + parseFloat(style.marginLeft) + parseFloat(style.marginRight);
  }
  // Width for the menu: that of its container minus the siblings in the same row (logo and navbar icons).
  function navRoom(list) {
    var box = list.parentElement, row = box.parentElement, rowStyle = getComputedStyle(row), boxStyle = getComputedStyle(box);
    var room = row.clientWidth - parseFloat(rowStyle.paddingLeft) - parseFloat(rowStyle.paddingRight)
      - parseFloat(boxStyle.paddingLeft) - parseFloat(boxStyle.paddingRight);
    if (rowStyle.display.indexOf('flex') >= 0 && rowStyle.flexDirection.indexOf('row') === 0) {
      Array.prototype.forEach.call(row.children, function (child) { if (child !== box) room -= outerWidth(child); });
    }
    return room;
  }
  var navResize = typeof ResizeObserver === 'function' ? new ResizeObserver(queueNavFit) : null, navWatched = [];
  function fitNav(list) {
    var more = list.querySelector(':scope > [data-p4b-nav-more]');
    if (!more) return;
    var items = list.querySelectorAll(':scope > [data-p4b-nav-item]'), copies = more.querySelectorAll('[data-p4b-nav-more-item]');
    var row = list.parentElement.parentElement;
    if (navResize && navWatched.indexOf(row) < 0) { navWatched.push(row); navResize.observe(row); }
    items.forEach(function (item) { item.hidden = false; });
    copies.forEach(function (copy) { copy.hidden = true; });
    more.hidden = true;
    if (!isRow(list) || items.length !== copies.length) return;
    var widths = Array.prototype.map.call(items, outerWidth), total = widths.reduce(function (a, b) { return a + b; }, 0);
    var room = navRoom(list);
    if (total <= room) return;
    more.hidden = false;
    room -= outerWidth(more);
    for (var i = items.length - 1; i >= 0 && total > room; i--) {
      items[i].hidden = true;
      copies[i].hidden = false;
      total -= widths[i];
    }
  }
  var navFitQueued = false;
  function queueNavFit() {
    if (navFitQueued) return;
    navFitQueued = true;
    requestAnimationFrame(function () {
      navFitQueued = false;
      document.querySelectorAll('[data-p4b-nav-overflow]').forEach(fitNav);
    });
  }
  // Scroll effects (NavbarTop.ScrollEffect): shadow class and background opacity (--p4b-scroll-progress).
  function onScroll() {
    document.querySelectorAll('[data-p4b-scroll-shadow]').forEach(function (el) {
      var cls = el.getAttribute('data-p4b-scroll-shadow');
      if (cls) el.classList.toggle(cls, window.scrollY > (parseInt(el.getAttribute('data-p4b-scroll-offset'), 10) || 0));
    });
    document.querySelectorAll('[data-p4b-scroll-soft]').forEach(function (el) {
      el.style.setProperty('--p4b-scroll-progress', String(Math.min(1, window.scrollY / window.innerHeight * 2)));
    });
  }
  function syncLayout() { queueNavFit(); onScroll(); }
  // Name of the chosen palette or typography, or null (no attribute) for the theme's own look.
  function variant(name) {
    var value = current.get(name);
    return value === 'default' ? null : value;
  }
  function apply(value) {
    current = merge(value);
    var scheme = current.get('color-scheme'), nav = current.get('navigation-type');
    if (nav === 'dual') nav = 'dual-nav'; // Same alias the server accepts.
    wanted = {
      'data-bs-theme': scheme === 'dark' || (scheme === 'auto' && media.matches) ? 'dark' : 'light',
      'data-navigation-type': nav === 'horizontal' || nav === 'combo' ? nav : nav === 'dual-nav' ? 'dual' : 'default',
      // The dual navbar has no narrow form (NavbarTop ignores it): the bar height must not change.
      'data-navbar-horizontal-shape': current.get('horizontal-navbar-shape') === 'slim' && nav !== 'dual-nav' ? 'slim' : 'default',
      'data-p4b-palette': variant('palette'),
      'data-p4b-typography': variant('typography')
    };
    collapsed = current.get('navbar-vertical-collapsed') === 'true';
    targetDir = current.get('rtl') === 'true' ? 'rtl' : 'ltr';
    enforce();
    syncSheets();
    syncControls();
  }
  function set(name, value) {
    var next = new URLSearchParams(current);
    next.set(name, value);
    write(next.toString());
    apply(next.toString());
    // Notifies ThemeState (if the tab has interactivity) of a change made without going through .NET.
    window.dispatchEvent(new CustomEvent('ph4blazor:themechange'));
  }

  var initial = read();
  if (new URLSearchParams(location.search).has('theme-control')) {
    initial = merge(location.search).toString();
    write(initial);
  } else if (initial !== null && readCookie() !== initial) {
    write(initial);
  }
  apply(initial);

  window.ph4blazorTheme = { apply: apply };
  new MutationObserver(enforce).observe(html, {
    attributes: true,
    attributeFilter: ['data-bs-theme', 'dir', 'class', 'data-navigation-type', 'data-navbar-horizontal-shape',
      'data-p4b-palette', 'data-p4b-typography']
  });
  // Stylesheets that did not exist yet (the script goes before the <link>s) or that Blazor's enhanced navigation
  // puts back with the server href. The callbacks are microtasks: they run before painting.
  new MutationObserver(syncSheets).observe(document.head || html, {
    childList: true, subtree: true, attributes: true, attributeFilter: ['href']
  });
  media.addEventListener('change', function () { apply(current.toString()); });
  window.addEventListener('storage', function (e) { if (e.key === key && e.newValue !== null) apply(e.newValue); });

  document.addEventListener('click', function (e) {
    var toggle = e.target.closest && e.target.closest('[data-p4b-theme-toggle]');
    if (toggle) set('color-scheme', isDark() ? 'light' : 'dark');
    var collapseToggle = e.target.closest && e.target.closest('[data-p4b-navbar-vertical-toggle]');
    if (collapseToggle) set('navbar-vertical-collapsed', String(!collapsed));
    var collapse = e.target.closest && e.target.closest('[data-p4b-collapse]');
    if (collapse) toggleCollapse(collapse);
    if (!e.target.closest) return;
    // A top menu link navigates: everything closes. A click outside closes whatever does not contain it.
    var navLink = e.target.closest('[data-p4b-nav-menu] a[href]');
    closeNav(navLink ? null : e.target);
    var navToggle = e.target.closest('[data-p4b-nav-dropdown]');
    if (navToggle && navToggle.hasAttribute('data-p4b-nav-hovered')) {
      navToggle.removeAttribute('data-p4b-nav-hovered');
    } else if (navToggle) {
      var openNav = navToggle.getAttribute('aria-expanded') !== 'true';
      if (openNav) closeNavSiblings(navToggle);
      setNavOpen(navToggle, openNav);
    }
  });
  document.addEventListener('pointerover', function (e) {
    if (e.pointerType !== 'mouse' || !e.target.closest) return;
    var toggle = e.target.closest('[data-p4b-nav-hover] > li > [data-p4b-nav-dropdown]');
    if (!toggle || toggle.disabled || toggle.getAttribute('aria-expanded') === 'true'
      || !isRow(toggle.parentElement.parentElement)) return;
    closeNavSiblings(toggle);
    setNavOpen(toggle, true);
    toggle.setAttribute('data-p4b-nav-hovered', '');
  });
  document.addEventListener('pointerout', function (e) {
    if (e.pointerType !== 'mouse' || !e.target.closest) return;
    var item = e.target.closest('[data-p4b-nav-hover] > li');
    if (!item || (e.relatedTarget && item.contains(e.relatedTarget))) return;
    var toggle = item.querySelector(':scope > [data-p4b-nav-dropdown][data-p4b-nav-hovered]');
    if (toggle) setNavOpen(toggle, false);
  });
  document.addEventListener('keydown', function (e) {
    if (e.key !== 'Escape') return;
    var open = document.querySelectorAll(navOpenSelector), focused = document.activeElement, target = null;
    if (!open.length) return;
    open.forEach(function (t) { if (t.parentElement.contains(focused)) target = t; });
    target = target || open[open.length - 1];
    setNavOpen(target, false);
    target.focus();
  });
  window.addEventListener('scroll', onScroll, { passive: true });
  // Navbars that appear later (interactive rendering, enhanced navigation): "More" is recalculated.
  new MutationObserver(function () {
    if (document.querySelector('[data-p4b-nav-overflow]')) queueNavFit();
  }).observe(html, { childList: true, subtree: true });
  // Settings panel (SettingsPanel) without interactivity: these settings are applied in place; everything
  // else changes the layout the server composes from the cookie, so the page is reloaded.
  var inPlace = ['color-scheme', 'rtl', 'palette', 'typography'];
  document.addEventListener('change', function (e) {
    if (!e.target.matches) return;
    if (e.target.matches('input[data-p4b-color-scheme]')) set('color-scheme', e.target.value);
    if (e.target.matches('input[data-p4b-theme-setting]')) {
      var setting = e.target.getAttribute('data-p4b-theme-setting');
      set(setting, e.target.type === 'checkbox' ? String(e.target.checked) : e.target.value);
      if (inPlace.indexOf(setting) < 0) location.reload();
    }
  });
  document.addEventListener('click', function (e) {
    if (!e.target.closest || !e.target.closest('[data-p4b-theme-reset]')) return;
    write(defaults);
    apply(defaults);
    location.reload();
  });
  document.addEventListener('DOMContentLoaded', function () {
    syncControls();
    syncLayout();
    if (document.fonts && document.fonts.ready) document.fonts.ready.then(queueNavFit);
    if (window.Blazor && window.Blazor.addEventListener) {
      window.Blazor.addEventListener('enhancedload', function () { syncControls(); syncLayout(); });
    }
  });
})();
""";
}
