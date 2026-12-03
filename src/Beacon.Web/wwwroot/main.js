import { dotnet } from './_framework/dotnet.js';

const canvas = document.getElementById('canvas');
const status = document.getElementById('status');

try {
  const { getAssemblyExports, getConfig, runMain, Module } = await dotnet.create();
  // raylib's GLFW backend draws into Module.canvas, so it must be set before Main calls InitWindow.
  Module.canvas = canvas;
  await runMain();
  const exports = await getAssemblyExports(getConfig().mainAssemblyName);

  status.textContent = 'Arrow keys move.';
  canvas.focus();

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
