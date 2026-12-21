// Keep the caption and playback controls, including on dynamically cloned clips.
for (const event of ["contextmenu", "dragstart"]) {
  document.addEventListener(event, e => {
    if (e.target instanceof HTMLVideoElement) e.preventDefault();
  }, true);
}
