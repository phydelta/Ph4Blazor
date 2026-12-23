// Version of an npm package received from the command line: checked before it is passed to npm, which on Windows is run
// through cmd.exe, so that nothing other than a version or a tag (`11.2.0`, `6.0.0-beta.1`, `latest`) reaches it.
export function versionDeNpm(version) {
  if (!/^[0-9A-Za-z][0-9A-Za-z.+-]*$/.test(version)) {
    throw new Error(`Versión no válida: ${version}`);
  }
  return version;
}
