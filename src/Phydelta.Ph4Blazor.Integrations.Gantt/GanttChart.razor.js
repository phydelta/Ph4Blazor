// Phydelta.Ph4Blazor.Integrations.Gantt · GanttChart (issue #152, ADR-020). Wrapper of DHTMLX Gantt Community Edition
// (MIT): it creates its own instance on the component's container and forwards to .NET the clicks, the opening of tasks
// (instead of the DHTMLX lightbox), the bar drags and the new links (which .NET can reject). It is loaded on demand on
// the first interactive render. DHTMLX ships in the package (vendor/dhtmlx-gantt/, copied with
// scripts/actualizar-dhtmlx-gantt.mjs): no CDN, no eval.

import { Gantt, escapeHTML } from './vendor/dhtmlx-gantt/dhtmlxgantt.js';

const PAQUETE = '/Phydelta.Ph4Blazor.Integrations.Gantt/';
const HOJAS = ['vendor/dhtmlx-gantt/dhtmlxgantt', 'css/gantt'];
const RAIZ = 'p4b-root';
const FORMATO = '%Y-%m-%d';

// Links the package style sheets if the page does not have them yet (the application can link them in the <head> to avoid
// the flicker). It is checked for each chart: Blazor's enhanced navigation may remove from the <head> what was added.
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
    enlace.setAttribute('data-p4b-gantt', '');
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

function esRtl() {
  return (document.documentElement.getAttribute('dir') ?? '').toLowerCase() === 'rtl';
}

// Timeline scales: the top row groups and the bottom one is the unit of each column. Month names come from the
// DHTMLX locale (i18n.setLocale).
function escalas(gantt, nombre) {
  const mes = gantt.date.date_to_str('%M');
  switch (nombre) {
    case 'week':
      return {
        minColumnWidth: 56,
        scales: [{ unit: 'month', step: 1, format: '%F %Y' }, { unit: 'week', step: 1, format: '%j %M' }],
      };
    case 'month':
      return {
        minColumnWidth: 64,
        scales: [{ unit: 'year', step: 1, format: '%Y' }, { unit: 'month', step: 1, format: '%M' }],
      };
    case 'quarter':
      return {
        minColumnWidth: 96,
        scales: [
          { unit: 'year', step: 1, format: '%Y' },
          { unit: 'quarter', step: 1, format: fecha => `${mes(fecha)} – ${mes(gantt.date.add(fecha, 2, 'month'))}` },
        ],
      };
    case 'year':
      return { minColumnWidth: 80, scales: [{ unit: 'year', step: 1, format: '%Y' }] };
    default:
      return {
        minColumnWidth: 36,
        scales: [{ unit: 'month', step: 1, format: '%F %Y' }, { unit: 'day', step: 1, format: '%j' }],
      };
  }
}

// The .NET tasks (DTO of GanttChart.SerializeTask) converted to the DHTMLX format.
function tareas(datos) {
  return (datos?.tasks ?? []).map(t => {
    const tarea = {
      id: t.id,
      text: t.text ?? '',
      start_date: t.start,
      parent: t.parent ?? RAIZ,
      progress: t.progress ?? 0,
      type: t.type ?? 'task',
      open: !!t.open,
      p4bCss: t.css ?? '',
      readonly: !!t.readonly,
    };
    if (t.type === 'milestone') {
      tarea.duration = 0;
    } else if (t.type === 'project') {
      // A summary keeps the .NET dates: without this DHTMLX recalculates them from the children (and changes them when one
      // is dragged) without notifying .NET. The computed ones go to $auto_start_date/$auto_end_date.
      tarea.end_date = t.end;
      tarea.auto_scheduling = false;
    } else {
      tarea.end_date = t.end;
    }
    return tarea;
  });
}

function enlaces(datos) {
  return (datos?.links ?? []).map(l => ({ id: l.id, source: l.source, target: l.target, type: l.type ?? '0', lag: l.lag ?? 0 }));
}

/**
 * Creates the chart. Returns the object that .NET handles it with (IJSObjectReference).
 * @param {HTMLElement} elemento Empty element of the component where the chart is drawn.
 * @param {any} dotnet DotNetObjectReference of the component.
 * @param {Record<string, any>} opciones The ones of GanttChart.BuildOptions and data (tasks and links).
 */
export async function create(elemento, dotnet, opciones) {
  await asegurarHojas();

  let destruido = false;
  let cargando = false;
  let estado = { ...opciones };
  delete estado.data;
  const llamar = (metodo, ...args) =>
    destruido ? Promise.resolve(null) : dotnet.invokeMethodAsync(metodo, ...args).catch(() => null);

  const gantt = Gantt.getGanttInstance();
  gantt.plugins({ keyboard_navigation: true });
  const aTexto = gantt.date.date_to_str(FORMATO);

  // Fixed configuration.
  const c = gantt.config;
  c.root_id = RAIZ;
  c.date_format = FORMATO;
  c.duration_unit = 'day';
  c.round_dnd_dates = true;
  c.work_time = false;
  c.details_on_create = false;
  c.details_on_dblclick = false; // Double click notifies .NET (onTaskDblClick, below), also in read-only mode.
  c.show_empty_state = false;
  c.wai_aria_attributes = true;
  c.keyboard_navigation = true;
  c.keyboard_navigation_cells = false;
  c.show_errors = false;
  c.fit_tasks = true;

  // Plain text: the task name is always escaped (on the bar and in the tree column).
  gantt.templates.task_text = (inicio, fin, tarea) => escapeHTML(tarea.text ?? '');
  gantt.templates.task_class = (inicio, fin, tarea) => tarea.p4bCss ?? '';
  gantt.templates.grid_row_class = (inicio, fin, tarea) => (tarea.readonly ? 'p4b-gantt-row-readonly' : '');

  function aplicar(o) {
    gantt.i18n.setLocale(o.locale || 'en');
    c.rtl = esRtl();
    c.readonly = !!o.readOnly;
    c.drag_move = c.drag_resize = c.drag_progress = !o.readOnly;
    c.drag_links = !o.readOnly && !!o.hasLinkAdd;
    c.show_grid = o.showGrid !== false;
    c.grid_width = o.gridWidth ?? 360;
    if (o.rowHeight) {
      c.row_height = o.rowHeight;
      c.bar_height = Math.max(16, Math.round(o.rowHeight * 0.6));
    }
    c.start_on_monday = o.firstDay === 1;
    const escala = escalas(gantt, o.scale);
    c.scales = escala.scales;
    c.min_column_width = escala.minColumnWidth;
    if (o.startDate && o.endDate) {
      c.start_date = gantt.date.str_to_date(FORMATO)(o.startDate);
      c.end_date = gantt.date.str_to_date(FORMATO)(o.endDate);
      c.fit_tasks = false;
    } else {
      c.start_date = undefined;
      c.end_date = undefined;
      c.fit_tasks = true;
    }
    if (o.height) {
      c.autosize = false;
      elemento.style.height = o.height; // CSSOM: the CSP does not block it.
    } else {
      c.autosize = 'y';
      elemento.style.removeProperty('height');
    }
    const texto = valor => escapeHTML(valor ?? '');
    c.columns = [
      { name: 'text', label: texto(o.taskNameText), tree: true, width: '*', min_width: 120, resize: true,
        template: tarea => escapeHTML(tarea.text ?? '') },
      { name: 'start_date', label: texto(o.startText), align: 'center', width: 96, resize: true },
      { name: 'duration', label: texto(o.durationText), align: 'center', width: 72 },
    ];
  }

  // Lightbox disabled: double click or Enter on a task notifies .NET (OnTaskOpen), also in read-only mode (DHTMLX
  // only opens its lightbox on editable tasks, so onBeforeLightbox is not used to notify).
  const abrir = id => {
    if (estado.hasTaskOpen && gantt.isTaskExists(id)) {
      llamar('NotifyTaskOpen', String(id));
    }
  };
  gantt.attachEvent('onBeforeLightbox', () => false);
  gantt.attachEvent('onTaskDblClick', id => {
    abrir(id);
    return false;
  });

  // The data belongs to .NET: no deleting, creating or moving tasks nor deleting links from DHTMLX (keyboard shortcuts and
  // dialogs). They are only allowed during loading and when removing a link that .NET rejects.
  let interno = false;
  const soloInterno = () => cargando || interno;
  gantt.attachEvent('onBeforeTaskDelete', soloInterno);
  gantt.attachEvent('onBeforeTaskAdd', soloInterno);
  gantt.attachEvent('onBeforeTaskMove', soloInterno);
  gantt.attachEvent('onBeforeLinkDelete', soloInterno);
  gantt.attachEvent('onTaskClick', id => {
    if (estado.hasTaskClick && gantt.isTaskExists(id)) {
      llamar('NotifyTaskClick', String(id));
    }
    return true; // Keeps the selection and the opening/closing of branches.
  });
  // Without the DHTMLX confirmation to delete a link: the application decides.
  gantt.attachEvent('onLinkDblClick', id => {
    if (estado.hasLinkDoubleClick && gantt.isLinkExists(id)) {
      llamar('NotifyLinkDoubleClick', String(id));
    }
    return false;
  });

  // Drags: the task is saved before and restored if .NET rejects it.
  const antes = new Map();
  gantt.attachEvent('onBeforeTaskDrag', (id, modo) => {
    const tarea = gantt.getTask(id);
    if (estado.readOnly || tarea.readonly) {
      return false;
    }
    antes.set(String(id), {
      start_date: new Date(tarea.start_date),
      end_date: new Date(tarea.end_date),
      duration: tarea.duration,
      progress: tarea.progress,
    });
    return true;
  });
  gantt.attachEvent('onAfterTaskDrag', async (id, modo) => {
    const clave = String(id);
    const previa = antes.get(clave);
    antes.delete(clave);
    if (!gantt.isTaskExists(id)) {
      return;
    }
    const tarea = gantt.getTask(id);
    const aceptado = await llamar('NotifyTaskChange', clave, modo, aTexto(tarea.start_date), aTexto(tarea.end_date),
      tarea.progress ?? 0);
    if (!aceptado && !destruido && previa && gantt.isTaskExists(id)) {
      Object.assign(gantt.getTask(id), previa);
      gantt.updateTask(id);
    }
  });

  // New links: only with a handler in .NET, which gives the final identifier or rejects them.
  gantt.attachEvent('onBeforeLinkAdd', () => cargando || (!estado.readOnly && !!estado.hasLinkAdd));
  gantt.attachEvent('onAfterLinkAdd', async (id, enlace) => {
    if (cargando) {
      return;
    }
    const definitivo = await llamar('NotifyLinkAdd', String(enlace.source), String(enlace.target), String(enlace.type));
    if (destruido || !gantt.isLinkExists(id)) {
      return;
    }
    if (definitivo) {
      gantt.changeLinkId(id, definitivo);
    } else {
      interno = true;
      try {
        gantt.deleteLink(id);
      } finally {
        interno = false;
      }
    }
  });

  // Replaces the data. On reload, the branches opened or closed by the user and the scroll position are kept.
  function cargar(datos, conservar) {
    const abiertas = new Map();
    let desplazamiento = null;
    if (conservar) {
      gantt.eachTask(t => { abiertas.set(String(t.id), !!t.$open); });
      desplazamiento = gantt.getScrollState();
    }
    cargando = true;
    try {
      gantt.clearAll();
      const nuevas = tareas(datos);
      for (const t of nuevas) {
        if (abiertas.has(String(t.id))) {
          t.open = abiertas.get(String(t.id));
        }
      }
      gantt.parse({ data: nuevas, links: enlaces(datos) });
    } finally {
      cargando = false;
    }
    if (desplazamiento) {
      gantt.scrollTo(desplazamiento.x, desplazamiento.y);
    }
  }

  // Keyboard shortcuts of the keyboard_navigation plugin that would change the data without going through .NET (Del deletes
  // with a DHTMLX dialog, Ctrl+Enter creates a subtask, Shift+←/→ change the parent). Enter opens the task like a double click.
  function ajustarTeclado() {
    const teclado = gantt.ext?.keyboardNavigation;
    if (!teclado) {
      return;
    }
    for (const atajo of ['delete', 'ctrl+enter', 'shift+left', 'shift+right']) {
      teclado.removeShortcut(atajo, 'taskRow');
    }
    teclado.addShortcut('enter', function () { abrir(this.taskId); }, 'taskRow');
  }

  aplicar(estado);
  gantt.init(elemento);
  ajustarTeclado();
  cargar(opciones.data, false);

  // DHTMLX only resizes with the window resize: the container can change width without it (Collapse, Tabs,
  // collapsed side menu…). Only the width: the height is changed by DHTMLX itself with autosize.
  let ancho = elemento.clientWidth;
  let pendiente = 0;
  const observador = typeof ResizeObserver === 'function'
    ? new ResizeObserver(() => {
      if (destruido || elemento.clientWidth === ancho || pendiente) return;
      pendiente = requestAnimationFrame(() => {
        pendiente = 0;
        if (destruido) return;
        ancho = elemento.clientWidth;
        gantt.setSizes();
      });
    })
    : null;
  observador?.observe(elemento);

  return {
    /** Replaces the tasks and the links. */
    setData(datos) {
      if (!destruido) cargar(datos, true);
    },
    /** Changes the options (those of GanttChart.BuildOptions). */
    setOptions(nuevas) {
      if (destruido) return;
      const previo = estado;
      estado = { ...estado, ...nuevas };
      aplicar(estado);
      // The locale, the grid and the height change the structure: the view is restarted (the data is kept).
      if (previo.locale !== estado.locale || previo.showGrid !== estado.showGrid || previo.gridWidth !== estado.gridWidth
        || previo.height !== estado.height || previo.taskNameText !== estado.taskNameText
        || previo.startText !== estado.startText || previo.durationText !== estado.durationText) {
        gantt.init(elemento);
        ajustarTeclado();
      } else {
        gantt.render();
      }
    },
    showDate(fecha) {
      if (!destruido) gantt.showDate(gantt.date.str_to_date(FORMATO)(fecha));
    },
    showTask(id) {
      if (destruido || !gantt.isTaskExists(id)) return;
      let padre = gantt.getParent(id);
      while (padre && padre !== RAIZ && gantt.isTaskExists(padre)) {
        gantt.open(padre);
        padre = gantt.getParent(padre);
      }
      gantt.showTask(id);
      gantt.selectTask(id);
    },
    /** ThemeState has changed: RTL or content width (collapsed side menu). */
    themeChanged() {
      if (destruido) return;
      requestAnimationFrame(() => {
        if (destruido) return;
        if (c.rtl !== esRtl()) {
          c.rtl = esRtl();
          gantt.init(elemento);
          ajustarTeclado();
        } else {
          gantt.setSizes();
        }
      });
    },
    dispose() {
      if (destruido) return;
      destruido = true;
      observador?.disconnect();
      if (pendiente) cancelAnimationFrame(pendiente);
      gantt.destructor();
    },
  };
}
