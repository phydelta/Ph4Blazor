// Phydelta.Ph4Blazor.Integrations.Calendar · EventCalendar (issue #36). Wrapper of FullCalendar 6 (MIT): it creates it on the
// component's container and forwards to .NET the clicks, the selection, the period changes and the drags (which .NET
// can cancel). It is loaded on demand on the first interactive render. FullCalendar ships in the package
// (vendor/fullcalendar/, copied with scripts/actualizar-fullcalendar.mjs): no CDN, no eval.

import FullCalendar from './vendor/fullcalendar/fullcalendar.js';
import './vendor/fullcalendar/locales-all.js';

const PAQUETE = '/Phydelta.Ph4Blazor.Integrations.Calendar/';
const HOJAS = ['vendor/fullcalendar/fullcalendar', 'css/calendar'];
const FUENTE_FIJA = 'p4b-static';
const FUENTE_DOTNET = 'p4b-provider';

// Links the package style sheets if the page does not have them yet (the application can link them in the <head> to avoid
// the flicker). It is checked for each calendar: Blazor's enhanced navigation may remove from the <head> what was added.
function asegurarHojas() {
  const enlaces = [...document.querySelectorAll('link[rel="stylesheet"]')];
  return Promise.all(HOJAS.map(hoja => {
    const existente = enlaces.find(l => (l.getAttribute('href') ?? '').includes(PAQUETE + hoja));
    if (existente) {
      return existente.sheet ? Promise.resolve() : esperarHoja(existente);
    }
    const enlace = document.createElement('link');
    enlace.rel = 'stylesheet';
    enlace.href = new URL(`./${hoja}.css`, import.meta.url).href;
    enlace.setAttribute('data-p4b-calendar', '');
    const espera = esperarHoja(enlace);
    document.head.appendChild(enlace);
    return espera;
  }));
}

function esperarHoja(enlace) {
  return new Promise(resolve => {
    const fin = () => { clearTimeout(limite); resolve(); };
    const limite = setTimeout(fin, 5000);
    enlace.addEventListener('load', fin, { once: true });
    enlace.addEventListener('error', fin, { once: true });
  });
}

function direccion() {
  return (document.documentElement.getAttribute('dir') ?? '').toLowerCase() === 'rtl' ? 'rtl' : 'ltr';
}

function clave(evento) {
  return evento?.extendedProps?.p4bKey ?? null;
}

const OPCIONES_CAMBIABLES = [
  'locale', 'firstDay', 'editable', 'selectable', 'dayMaxEvents', 'weekNumbers', 'nowIndicator', 'slotMinTime',
  'slotMaxTime', 'height',
];

/**
 * Creates the calendar. Returns the object that .NET handles it with (IJSObjectReference).
 * @param {HTMLElement} elemento Empty container of the component.
 * @param {any} dotnet DotNetObjectReference of the component.
 * @param {Record<string, any>} opciones The ones of EventCalendar.BuildMutableOptions + initialView, initialDate, events and
 *   hasProvider.
 */
export async function create(elemento, dotnet, opciones) {
  await asegurarHojas();

  let destruido = false;
  let estado = { ...opciones };
  const llamar = (metodo, ...args) =>
    destruido ? Promise.resolve(null) : dotnet.invokeMethodAsync(metodo, ...args).catch(() => null);

  const fuentes = [{ id: FUENTE_FIJA, events: opciones.events ?? [] }];
  if (opciones.hasProvider) {
    fuentes.push({
      id: FUENTE_DOTNET,
      events: (info, exito, fallo) => {
        if (destruido) {
          exito([]);
          return;
        }
        dotnet.invokeMethodAsync('FetchEvents', info.startStr, info.endStr).then(exito, fallo);
      },
    });
  }

  async function cambio(tipo, info) {
    const aceptado = await llamar('NotifyEventChange', tipo, clave(info.event), info.event.startStr,
      info.event.endStr || null, info.event.allDay);
    if (!aceptado && !destruido) {
      info.revert();
    }
  }

  const config = {
    initialView: opciones.initialView,
    headerToolbar: false,
    direction: direccion(),
    weekNumberCalculation: 'local',
    stickyHeaderDates: false,
    eventSources: fuentes,
    eventInteractive: !!opciones.hasEventClick,
    datesSet: info => {
      llamar('NotifyDatesSet', info.view.type, info.view.title, info.startStr, info.endStr,
        info.view.calendar.formatIso(info.view.currentStart, true), info.view.calendar.formatIso(info.view.currentEnd, true));
    },
    eventClick: info => {
      if (!estado.hasEventClick) {
        return; // No handler: an event with a url navigates (FullCalendar behavior).
      }
      info.jsEvent.preventDefault();
      llamar('NotifyEventClick', clave(info.event));
    },
    dateClick: info => {
      if (estado.hasDateClick) {
        llamar('NotifyDateClick', info.dateStr, info.allDay, info.view.type);
      }
    },
    select: info => {
      if (estado.hasSelect) {
        llamar('NotifySelect', info.startStr, info.endStr, info.allDay);
      }
    },
    eventDrop: info => { cambio('drop', info); },
    eventResize: info => { cambio('resize', info); },
  };
  for (const nombre of OPCIONES_CAMBIABLES) {
    if (opciones[nombre] !== undefined && opciones[nombre] !== null) {
      config[nombre] = opciones[nombre];
    }
  }
  if (opciones.initialDate) {
    config.initialDate = opciones.initialDate;
  }

  const calendario = new FullCalendar.Calendar(elemento, config);
  calendario.render();

  return {
    /** Replaces the fixed events. */
    setEvents(eventos) {
      if (destruido) return;
      calendario.batchRendering(() => {
        calendario.getEventSourceById(FUENTE_FIJA)?.remove();
        calendario.addEventSource({ id: FUENTE_FIJA, events: eventos ?? [] });
      });
    },
    /** Asks .NET again for the events of the visible range. */
    refetch() {
      if (destruido) return;
      calendario.getEventSourceById(FUENTE_DOTNET)?.refetch();
    },
    /** Changes options (those of OPCIONES_CAMBIABLES and the has* ones of the handlers). */
    setOptions(nuevas) {
      if (destruido) return;
      estado = { ...estado, ...nuevas };
      calendario.batchRendering(() => {
        for (const nombre of OPCIONES_CAMBIABLES) {
          if (nuevas[nombre] !== undefined && nuevas[nombre] !== null) {
            calendario.setOption(nombre, nuevas[nombre]);
          }
        }
        calendario.setOption('eventInteractive', !!estado.hasEventClick);
      });
    },
    /** prev, next, today or updateSize. */
    command(nombre) {
      if (destruido) return;
      switch (nombre) {
        case 'prev': calendario.prev(); break;
        case 'next': calendario.next(); break;
        case 'today': calendario.today(); break;
        case 'updateSize': calendario.updateSize(); break;
        default: break;
      }
    },
    changeView(vista) {
      if (!destruido) calendario.changeView(vista);
    },
    gotoDate(fecha) {
      if (!destruido) calendario.gotoDate(fecha);
    },
    /** ThemeState has changed: RTL or content width (collapsed side menu). */
    themeChanged() {
      if (destruido) return;
      requestAnimationFrame(() => {
        if (destruido) return;
        const dir = direccion();
        if (calendario.getOption('direction') !== dir) {
          calendario.setOption('direction', dir);
        }
        calendario.updateSize();
      });
    },
    dispose() {
      if (destruido) return;
      destruido = true;
      calendario.destroy();
    },
  };
}
