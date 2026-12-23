// Client JS initializer of the demo (loaded by blazor.web.js on its own; a file from the origin, valid with the strict CSP).
//
// Language (#81, docs/localization.md): the server writes in <html lang> the one of the request (browser or the selector's
// cookie). WebAssembly starts with that culture (applicationCulture) and Program.cs reads it with demoIdioma() so that the
// interactive mode matches the prerender. It also loads the satellite assemblies of all cultures: the page
// /localizacion renders in the other language with <Ph4Culture> without reloading (#74, #82).
export function beforeWebStart(options) {
  globalThis.ph4DemoIdioma = () => document.documentElement.lang || 'en';
  const webAssembly = options.webAssembly ?? (options.webAssembly = {});
  webAssembly.applicationCulture ??= globalThis.ph4DemoIdioma();
  const anterior = webAssembly.configureRuntime;
  webAssembly.configureRuntime = builder => {
    anterior?.(builder);
    builder.withConfig({ loadAllSatelliteResources: true });
  };
}
