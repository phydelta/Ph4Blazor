// Module of LeafletMap (#37): loads Leaflet and its plugins once per page and manages each map.
//
// Leaflet 1.9 and its plugins (leaflet.markercluster, leaflet.tilelayer.colorfilter) are UMD and the plugins extend the
// global `L` object, so they cannot be imported as modules: their <script> (and the style sheets as <link>) are injected
// from the same origin, in order and only once (see docs/decisions/ADR-012-leaflet.md). With the recommended CSP,
// `script-src 'self'` and `style-src 'self'` are enough; Leaflet places everything via CSSOM (no style attributes).

const base = new URL('./', import.meta.url);
const recurso = ruta => new URL(ruta, base).href;

const SCRIPT_LEAFLET = 'vendor/leaflet/leaflet.js';
const SCRIPTS_PLUGINS = [
  'vendor/leaflet.markercluster/leaflet.markercluster.js',
  'vendor/leaflet.tilelayer.colorfilter/leaflet-tilelayer-colorfilter.js',
];
const HOJAS = [
  'vendor/leaflet/leaflet.css',
  'vendor/leaflet.markercluster/MarkerCluster.css',
  'vendor/leaflet.markercluster/MarkerCluster.Default.css',
];

let carga = null;

function cargarElemento(etiqueta, href, crear) {
  const selector = `${etiqueta}[data-p4b-leaflet="${href}"]`;
  const existente = document.head.querySelector(selector);
  if (existente?.dataset.p4bLeafletCargado === 'true') {
    return Promise.resolve();
  }

  return new Promise((resolve, reject) => {
    const elemento = existente ?? crear();
    elemento.addEventListener('load', () => {
      elemento.dataset.p4bLeafletCargado = 'true';
      resolve();
    }, { once: true });
    elemento.addEventListener('error', () => reject(new Error(`No se pudo cargar ${href}.`)), { once: true });
    if (!existente) {
      elemento.dataset.p4bLeaflet = href;
      document.head.appendChild(elemento);
    }
  });
}

function cargarScript(ruta) {
  const href = recurso(ruta);
  return cargarElemento('script', href, () => {
    const script = document.createElement('script');
    script.src = href;
    script.async = false;
    return script;
  });
}

function cargarHoja(ruta) {
  const href = recurso(ruta);
  return cargarElemento('link', href, () => {
    const link = document.createElement('link');
    link.rel = 'stylesheet';
    link.href = href;
    return link;
  });
}

// Loads (once) the style sheets and the scripts: Leaflet first and then the plugins, which need `window.L`.
function cargarLeaflet() {
  carga ??= Promise.all([
    ...HOJAS.map(cargarHoja),
    (window.L?.version?.startsWith('1.') ? Promise.resolve() : cargarScript(SCRIPT_LEAFLET))
      .then(() => Promise.all(SCRIPTS_PLUGINS.map(cargarScript))),
  ]).then(() => {
    window.L.Icon.Default.imagePath = recurso('vendor/leaflet/images/');
  }).catch(error => {
    carga = null;
    throw error;
  });
  return carga;
}

// MapColorFilters values (mirror of MapTypes.cs). A theme can replace them with the custom properties
// --p4b-leaflet-filter-dark and --p4b-leaflet-filter-light (filters separated by spaces); if it does not define them, the received ones are used.
const FILTROS_DEL_PAQUETE = {
  dark: ['invert:100%', 'grayscale:60%', 'bright:85%', 'contrast:105%'],
  light: ['saturate:80%', 'bright:102%'],
};

function filtroDelTema(elemento, filtro) {
  const clave = filtro.join('|');
  for (const [nombre, valores] of Object.entries(FILTROS_DEL_PAQUETE)) {
    if (clave !== valores.join('|')) continue;
    const definido = getComputedStyle(elemento).getPropertyValue(`--p4b-leaflet-filter-${nombre}`).trim();
    return definido ? definido.split(/\s+/) : filtro;
  }
  return filtro;
}

// Whether a style sheet forces the size of the marker icons (a hidden probe with a width set via CSSOM does not keep it).
function tamanoDeIconoForzado(contenedor) {
  const prueba = document.createElement('div');
  prueba.className = 'leaflet-marker-icon';
  prueba.style.width = '1px';
  prueba.style.height = '1px';
  prueba.style.visibility = 'hidden';
  contenedor.appendChild(prueba);
  const forzado = prueba.getBoundingClientRect().width !== 1;
  prueba.remove();
  return forzado;
}

/**
 * Creates the map in `element` and returns the object that controls it.
 * @param {HTMLElement} element Container (Blazor does not touch its attributes again).
 * @param {HTMLElement} store Hidden store with the popups that Blazor renders.
 * @param {any} dotnet DotNetObjectReference of the component.
 * @param {any} opciones Initial options (see LeafletMap.razor.cs).
 */
export async function create(element, store, dotnet, opciones) {
  await cargarLeaflet();
  return new MapaLeaflet(element, store, dotnet, opciones);
}

class MapaLeaflet {
  constructor(element, store, dotnet, o) {
    const L = window.L;
    this.L = L;
    this.element = element;
    this.store = store;
    this.dotnet = dotnet;
    this.closeLabel = o.closeLabel;
    this.notifyMarkerClick = o.notifyMarkerClick;
    this.marcadores = new Map();
    this.capas = [];
    this.controlCapas = null;
    this.grupo = null;
    this.opcionesMarcadores = null;
    this.filtro = filtroDelTema(element, o.colorFilter ?? []);

    const opcionesMapa = {
      center: [o.latitude, o.longitude],
      zoom: o.zoom,
      zoomSnap: o.zoomSnap,
      zoomControl: false,
      scrollWheelZoom: o.scrollWheelZoom,
      keyboard: o.keyboard,
    };
    if (o.minZoom != null) opcionesMapa.minZoom = o.minZoom;
    if (o.maxZoom != null) opcionesMapa.maxZoom = o.maxZoom;
    this.map = L.map(element, opcionesMapa);
    // A theme can force `width/height: auto !important` on .leaflet-marker-icon: the default icon would show at the natural
    // size of its @2x version. In that case the 25×41 image is always used.
    this.iconoLeaflet = tamanoDeIconoForzado(element) ? new L.Icon.Default({ iconRetinaUrl: 'marker-icon.png' }) : null;
    if (o.zoomControl) {
      L.control.zoom({ zoomInTitle: o.zoomInTitle, zoomOutTitle: o.zoomOutTitle }).addTo(this.map);
    }

    this.setTileLayers(o.tileLayers, o.colorFilter ?? []);
    this.setMarkers(o.markers, o.markerOptions);

    if (o.notifyClick) {
      this.map.on('click', e => this.invocar('OnMapClickFromJs', e.latlng.lat, e.latlng.lng));
    }
    this.map.on('moveend', () => this.notificarVista('moveend'));
    this.map.on('zoomend', () => this.notificarVista('zoomend'));
    this.map.on('popupopen', e => this.etiquetarCierre(e.popup));

    // Resizes the map if the container's size changes (tabs, collapsibles, panels).
    this.observadorTamano = new ResizeObserver(() => this.map?.invalidateSize());
    this.observadorTamano.observe(element);
    // Resizes the open popup if its Blazor content changes size.
    // Only if it really changes: update() inserts the content again, which the observer notifies again.
    this.tamanosPopup = new WeakMap();
    this.observadorPopup = new ResizeObserver(entradas => {
      let cambio = false;
      for (const entrada of entradas) {
        const { width, height } = entrada.contentRect;
        const previo = this.tamanosPopup.get(entrada.target);
        this.tamanosPopup.set(entrada.target, { width, height });
        cambio ||= previo !== undefined && (previo.width !== width || previo.height !== height) && width > 0;
      }
      if (cambio) this.popupAbierto?.update();
    });
  }

  invocar(metodo, ...args) {
    // After dispose (or with the circuit disconnected) the call is discarded.
    this.dotnet?.invokeMethodAsync(metodo, ...args).catch(() => { });
  }

  notificarVista(tipo) {
    if (!this.map) return;
    const c = this.map.getCenter();
    const b = this.map.getBounds();
    this.invocar('OnViewChangedFromJs', tipo, c.lat, c.lng, this.map.getZoom(),
      b.getSouth(), b.getWest(), b.getNorth(), b.getEast());
  }

  etiquetarCierre(popup) {
    const aspa = popup.getElement()?.querySelector('.leaflet-popup-close-button');
    if (aspa && this.closeLabel) {
      aspa.setAttribute('aria-label', this.closeLabel);
      aspa.setAttribute('title', this.closeLabel);
    }
  }

  // --- Tiles -------------------------------------------------------------------------------------------------

  setTileLayers(capas, filtro) {
    const L = this.L;
    this.filtro = filtro ? filtroDelTema(this.element, filtro) : this.filtro;
    for (const capa of this.capas) capa.layer.remove();
    this.controlCapas?.remove();
    this.controlCapas = null;

    this.capas = (capas ?? []).map(c => {
      const opciones = { attribution: c.attribution, maxZoom: c.maxZoom, colorFilter: this.filtro };
      if (c.subdomains) opciones.subdomains = c.subdomains;
      if (c.minZoom != null) opciones.minZoom = c.minZoom;
      return { name: c.name, layer: L.tileLayer(c.url, opciones) };
    });

    if (this.capas.length > 0) {
      this.capas[0].layer.addTo(this.map);
    }
    if (this.capas.length > 1) {
      const bases = {};
      this.capas.forEach((c, i) => { bases[c.name ?? `${i + 1}`] = c.layer; });
      this.controlCapas = L.control.layers(bases).addTo(this.map);
    }
  }

  setColorFilter(filtro) {
    this.filtro = filtroDelTema(this.element, filtro ?? []);
    for (const capa of this.capas) capa.layer.updateColorFilter(this.filtro);
  }

  // --- Markers -----------------------------------------------------------------------------------------------

  setMarkers(marcadores, opciones) {
    const L = this.L;
    const clave = JSON.stringify(opciones ?? {});
    if (clave !== this.opcionesMarcadores) {
      // The group (cluster or not) or a shared option (icon, popup width) changes: all of them are created again.
      this.quitarTodos();
      this.grupo?.remove();
      this.opcionesMarcadores = clave;
      this.iconoPorDefecto = opciones?.icon ?? null;
      this.popupMinWidth = opciones?.popupMinWidth ?? null;
      this.grupo = opciones?.cluster && L.markerClusterGroup
        ? L.markerClusterGroup(this.opcionesClusteres(opciones.clusterOptions))
        : L.featureGroup();
      this.grupo.addTo(this.map);
    }

    const siguientes = new Map();
    const nuevos = [];
    for (const m of marcadores ?? []) {
      const firma = JSON.stringify(m);
      const actual = this.marcadores.get(m.id);
      if (actual && actual.firma === firma) {
        siguientes.set(m.id, actual);
        this.marcadores.delete(m.id);
        continue;
      }
      const entrada = this.crearMarcador(m, firma);
      siguientes.set(m.id, entrada);
      nuevos.push(entrada.marker);
    }

    for (const entrada of this.marcadores.values()) this.quitar(entrada);
    this.marcadores = siguientes;
    if (nuevos.length > 0) {
      if (this.grupo.addLayers) this.grupo.addLayers(nuevos); else nuevos.forEach(n => this.grupo.addLayer(n));
    }
  }

  opcionesClusteres(o) {
    const opciones = {
      maxClusterRadius: o?.maxClusterRadius ?? 80,
      spiderfyOnMaxZoom: o?.spiderfyOnMaxZoom ?? true,
      showCoverageOnHover: o?.showCoverageOnHover ?? true,
      zoomToBoundsOnClick: o?.zoomToBoundsOnClick ?? true,
    };
    if (o?.disableClusteringAtZoom != null) opciones.disableClusteringAtZoom = o.disableClusteringAtZoom;
    return opciones;
  }

  crearIcono(icono) {
    if (!icono?.url) return null;
    const opciones = { iconUrl: icono.url };
    if (icono.width != null && icono.height != null) {
      opciones.iconSize = [icono.width, icono.height];
      opciones.iconAnchor = [Math.round(icono.width / 2), icono.height];
      opciones.popupAnchor = [0, -icono.height];
    }
    return this.L.icon(opciones);
  }

  crearMarcador(m, firma) {
    const L = this.L;
    const opciones = { keyboard: true, riseOnHover: true };
    if (m.title) {
      opciones.title = m.title;
      opciones.alt = m.title;
    }
    const icono = this.crearIcono(m.icon ?? this.iconoPorDefecto) ?? this.iconoLeaflet;
    if (icono) opciones.icon = icono;

    const marker = L.marker([m.latitude, m.longitude], opciones);
    const opcionesPopup = this.popupMinWidth != null ? { minWidth: this.popupMinWidth } : {};
    if (m.template) {
      // The popup receives its own container (from JS); the Blazor content moves into it when opened and goes back when closed.
      const anfitrion = document.createElement('div');
      marker.bindPopup(anfitrion, opcionesPopup);
      marker.on('popupopen', e => this.abrirPlantilla(m.id, anfitrion, e.popup));
      marker.on('popupclose', () => this.cerrarPlantilla(m.id, anfitrion));
    } else if (m.popup) {
      // Text, never HTML.
      const texto = document.createElement('div');
      texto.textContent = m.popup;
      marker.bindPopup(texto, opcionesPopup);
    }
    if (this.notifyMarkerClick) {
      marker.on('click', () => this.invocar('OnMarkerClickFromJs', m.id));
    }
    return { id: m.id, firma, marker };
  }

  hueco(id) {
    for (const hijo of this.store.children) {
      if (hijo.getAttribute('data-p4b-popup') === id) return hijo;
    }
    return null;
  }

  abrirPlantilla(id, anfitrion, popup) {
    const contenido = this.hueco(id)?.firstElementChild;
    if (contenido) {
      anfitrion.appendChild(contenido);
      this.observadorPopup.observe(contenido);
    }
    this.popupAbierto = popup;
    popup.update();
  }

  cerrarPlantilla(id, anfitrion) {
    const contenido = anfitrion.firstElementChild;
    if (this.popupAbierto && !this.popupAbierto.isOpen()) this.popupAbierto = null;
    if (!contenido) return;
    this.observadorPopup.unobserve(contenido);
    this.tamanosPopup.delete(contenido);
    const hueco = this.hueco(id);
    if (hueco) {
      hueco.appendChild(contenido);
    } else {
      contenido.remove(); // Blazor has already removed the slot (the marker no longer exists).
    }
  }

  quitar(entrada) {
    entrada.marker.closePopup();
    entrada.marker.off();
    this.grupo?.removeLayer(entrada.marker);
  }

  quitarTodos() {
    for (const entrada of this.marcadores.values()) this.quitar(entrada);
    this.marcadores.clear();
  }

  // --- View --------------------------------------------------------------------------------------------------

  setView(lat, lng, zoom) {
    this.map.setView([lat, lng], zoom ?? this.map.getZoom());
  }

  fitBounds(sur, oeste, norte, este, margen) {
    this.map.fitBounds([[sur, oeste], [norte, este]], margen ? { padding: [margen, margen] } : undefined);
  }

  invalidateSize() {
    this.map.invalidateSize();
  }

  dispose() {
    this.observadorTamano?.disconnect();
    this.observadorPopup?.disconnect();
    if (this.map) {
      // Returns to its slot the content of a popup that was open before the map is removed.
      this.map.closePopup();
      this.quitarTodos();
      this.map.off();
      this.map.remove();
    }
    this.map = null;
    this.dotnet = null;
  }
}
