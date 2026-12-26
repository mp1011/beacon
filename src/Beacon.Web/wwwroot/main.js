import { dotnet } from './_framework/dotnet.js';

const canvas = document.getElementById('canvas');
const status = document.getElementById('status');

try {
  const { getAssemblyExports, getConfig, runMain, Module } = await dotnet.create();
  // raylib's GLFW backend draws into Module.canvas, so it must be set before Main calls InitWindow.
  Module.canvas = canvas;
  await runMain();
  const exports = await getAssemblyExports(getConfig().mainAssemblyName);

  // /enemy_test/{name} opens the test map of one enemy type.
  const enemyTest = /^\/enemy_test\/([^/]+)\/?$/.exec(window.location.pathname);
  if (enemyTest) {
    exports.Beacon.Web.Program.RequestEnemyTest(decodeURIComponent(enemyTest[1]));
  }

  status.textContent = 'Arrow keys move. S jumps. 1 and 2 warp to a level.';
  canvas.focus();

  // The canvas backing store matches device pixels, so the browser never resamples the already-scaled image.
  const resize = () => {
    const ratio = window.devicePixelRatio || 1;
    exports.Beacon.Web.Program.Resize(
      Math.max(1, Math.round(window.innerWidth * ratio)),
      Math.max(1, Math.round(window.innerHeight * ratio)));
  };
  window.addEventListener('resize', resize);
  resize();

  // Alt+M: the dev server (tools/Beacon.DevServer) sends the saved map. The game asks and takes the answer in a
  // later frame, as its loop cannot wait.
  const fetchWorld = async () => {
    try {
      const response = await fetch('/world', { cache: 'no-store' });
      if (response.ok) {
        exports.Beacon.Web.Program.ReceiveWorld(new Uint8Array(await response.arrayBuffer()));
      } else if (response.status === 404) {
        exports.Beacon.Web.Program.ReceiveWorldError('This server has no /world. Serve with tools/Beacon.DevServer.');
      } else {
        exports.Beacon.Web.Program.ReceiveWorldError(await response.text());
      }
    } catch (error) {
      exports.Beacon.Web.Program.ReceiveWorldError(`The map could not be fetched. ${error.message}`);
    }
  };

  let previous;
  const frame = (timestamp) => {
    const elapsedSeconds = previous === undefined ? 0 : (timestamp - previous) / 1000;
    previous = timestamp;
    exports.Beacon.Web.Program.Frame(elapsedSeconds);
    if (exports.Beacon.Web.Program.TakeWorldRequest()) {
      fetchWorld();
    }
    requestAnimationFrame(frame);
  };
  requestAnimationFrame(frame);
} catch (error) {
  status.textContent = `Failed to start: ${error}`;
  throw error;
}
