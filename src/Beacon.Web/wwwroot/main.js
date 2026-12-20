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

  status.textContent = 'Arrow keys move. Space jumps. 1 and 2 warp to a level.';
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

  let previous;
  const frame = (timestamp) => {
    const elapsedSeconds = previous === undefined ? 0 : (timestamp - previous) / 1000;
    previous = timestamp;
    exports.Beacon.Web.Program.Frame(elapsedSeconds);
    requestAnimationFrame(frame);
  };
  requestAnimationFrame(frame);
} catch (error) {
  status.textContent = `Failed to start: ${error}`;
  throw error;
}
