(() => {
  "use strict";

  const one = (selector, root = document) => root.querySelector(selector);
  const all = (selector, root = document) => Array.from(root.querySelectorAll(selector));

  // Direct links to the film, portraits and captures still work without scripting.
  function action(link, onPress) {
    const button = document.createElement("button");
    button.type = "button";
    button.className = link.className;
    Object.assign(button.dataset, link.dataset);
    button.append(...link.childNodes);
    button.addEventListener("click", () => onPress(button));
    link.replaceWith(button);
    return button;
  }

  function navigation() {
    const toggle = one(".menu-toggle");
    const chapters = one("#chapters");
    const narrow = matchMedia("(max-width: 58em)");
    const isOpen = () => toggle.getAttribute("aria-expanded") === "true";
    const close = () => toggle.setAttribute("aria-expanded", "false");
    toggle.hidden = false;
    toggle.addEventListener("click", () => toggle.setAttribute("aria-expanded", String(!isOpen())));
    chapters.addEventListener("click", close);
    narrow.addEventListener("change", () => {
      if (!narrow.matches) close();
    });
    document.addEventListener("keydown", event => {
      if (event.key === "Escape" && isOpen()) {
        close();
        toggle.focus();
      }
    });
    function dismiss(event) {
      if (isOpen() && !toggle.contains(event.target) && !chapters.contains(event.target)) close();
    }
    document.addEventListener("pointerdown", dismiss);
    document.addEventListener("focusin", dismiss);
  }

  // Keep focus on the pressed portrait. Only its artwork dissolves.
  let transition;
  function dissolve(target, update) {
    transition?.skipTransition();
    if (!document.startViewTransition || matchMedia("(prefers-reduced-motion: reduce)").matches) {
      update();
      return;
    }
    one(".changing")?.classList.remove("changing");
    target.classList.add("changing");
    const current = document.startViewTransition(update);
    transition = current;
    // Superseding a dissolve rejects ready, while its content update still runs.
    current.ready.catch(error => {
      if (error.name !== "AbortError") console.error(error);
    });
    current.finished.finally(() => {
      if (transition === current) {
        target.classList.remove("changing");
        transition = null;
      }
    });
  }

  const features = [
    ["anubis", "Anubis holds his scales against the golden rim of an eclipsed sun."],
    ["inti", "Inti stands before a darkened sun in his golden headdress."],
    ["raijin", "Raijin and his drums stand out against the eclipse."],
    ["zeus", "Lightning forks above Zeus and his raised bolt."]
  ];

  function portraits() {
    const picture = one(".key-art");
    const original = one("source", picture).cloneNode();
    const chosen = one(".chosen");
    const pager = one(".pager");
    let position = 0;
    let turn = 0;
    let displayed = "anubis";

    async function move(offset) {
      position = (position + offset + features.length) % features.length;
      const order = ++turn;
      const [id, description] = features[position];
      const hero = one(`[data-god="${id}"]`);
      const realm = hero.closest("article");
      const photo = new Image(2400, 1350);
      photo.alt = description;
      photo.dataset.portrait = id;
      photo.sizes = "100vw";
      photo.srcset = [960, 1440, 1920, 2400].map(width => `media/poster-${id}-${width}.webp ${width}w`).join(", ");
      photo.src = `media/poster-${id}-1440.webp`;
      try {
        await photo.decode();
      } catch {
        if (order === turn) position = features.findIndex(([name]) => name === displayed);
        return;
      }
      if (order !== turn) return;
      dissolve(picture, () => {
        if (order !== turn) return;
        displayed = id;
        picture.replaceChildren(photo);
        if (id === "anubis") picture.prepend(original);
        one("img", chosen).src = `media/seal-${id}.webp`;
        one("strong", chosen).textContent = one("strong", hero).textContent;
        one(".eyebrow", chosen).textContent = one(".eyebrow", realm).textContent;
        chosen.hash = realm.id;
      });
    }

    chosen.addEventListener("click", () => one(`[data-god="${displayed}"]`).click());
    all("button", pager).forEach((button, i) => button.addEventListener("click", () => move(i ? 1 : -1)));
    pager.hidden = false;
  }

  function selection(list, select) {
    const buttons = all("a", list).map((link, index) => {
      const button = action(link, current => {
        const same = current.getAttribute("aria-pressed") === "true";
        for (const item of buttons) item.setAttribute("aria-pressed", String(item === current));
        select(current, same);
      });
      button.setAttribute("aria-pressed", String(index === 0));
      return button;
    });
  }

  function pantheons() {
    for (const realm of all(".realm")) {
      const photo = one(".reveal", realm);
      selection(one(".roster", realm), (current, same) => {
        if (same) return;
        const { god, power, quote, description } = current.dataset;
        one(".speaker", realm).textContent = one("strong", current).textContent;
        one(".quote", realm).textContent = `“${quote}”`;
        one(".ultimate strong", realm).textContent = power;
        one(".ultimate img", realm).src = `media/seal-${god}.webp`;
        dissolve(photo, () => {
          if (current.getAttribute("aria-pressed") !== "true") return;
          photo.alt = description;
          photo.srcset = [640, 1120, 1760].map(width => `media/${god}-${width}.webp ${width}w`).join(", ");
          photo.src = `media/${god}-1120.webp`;
        });
      });
    }
  }

  function gameplay() {
    let video = one(".cut video");
    let observer;
    // Some engines leave even a default captions track disabled. Set it once
    // so native controls can preserve the viewer’s choice across scene changes.
    if (video.textTracks?.length) video.textTracks[0].mode = "showing";
    if (typeof IntersectionObserver === "function") {
      observer = new IntersectionObserver(entries => {
        for (const entry of entries) {
          if (entry.target === video && !entry.isIntersecting && !video.matches(":fullscreen")) video.pause();
        }
      });
      observer.observe(video);
    }
    selection(one(".scenes"), current => {
      const { scene, mode, summary } = current.dataset;
      const src = `media/${scene}.mp4`;
      if (video.getAttribute("src") !== src) {
        // Replace the media element so a previous scene’s active cue cannot linger.
        const previous = video;
        const captions = previous.textTracks?.[0]?.mode || "showing";
        previous.pause();
        observer?.unobserve(previous);
        one("#current-clip").textContent = one("strong", current).textContent;
        one(".cut .eyebrow").textContent = mode;
        one("#clip-description").textContent = summary;
        video = previous.cloneNode(false);
        const track = one("track", previous).cloneNode();
        track.default = captions === "showing";
        track.src = `media/${scene}.vtt`;
        video.append(track);
        video.poster = `media/${scene}.webp`;
        video.src = src;
        video.muted = previous.muted;
        video.volume = previous.volume;
        video.playbackRate = previous.playbackRate;
        previous.replaceWith(video);
        if (track.track) track.track.mode = captions;
        observer?.observe(video);
      }
      video.scrollIntoView({ block: "nearest" });
      video.play().catch(() => { /* Native controls remain available. */ });
    });
  }

  function filmError(video) {
    video.addEventListener("error", () => {
      const message = document.createElement("p");
      message.className = "unavailable";
      message.setAttribute("role", "status");
      message.textContent = "The film could not load. The full transcript with scene descriptions is available below.";
      const poster = new Image(1200, 675);
      poster.alt = "Athena and Amaterasu face each other under the eclipse.";
      poster.src = video.poster;
      video.replaceWith(poster, message);
    }, { once: true });
  }

  function dialogAction(link, dialog, open) {
    const button = action(link, invoker => {
      invoker.focus();
      open();
      dialog.showModal();
    });
    button.setAttribute("aria-haspopup", "dialog");
    button.setAttribute("aria-controls", dialog.id);
  }

  function dialogs() {
    if (!window.HTMLDialogElement?.prototype.showModal) return;
    const cinema = one("#cinema");
    const viewer = one("#viewer");
    const launch = one("#launch");
    const feature = one("template", cinema).content;
    const platform = navigator.userAgentData?.platform || navigator.platform || "";
    const sameMac = ["127.0.0.1", "localhost", "[::1]"].includes(location.hostname)
      && /^mac/i.test(platform) && !navigator.maxTouchPoints && !matchMedia("(pointer: coarse)").matches;
    const play = one("[data-play]");
    if (sameMac) {
      const game = one("#local-game");
      game.href = "http://127.0.0.1:8174/";
      game.hidden = false;
      one("span", play).textContent = "Play in browser";
      one("ol li", launch).textContent = "Choose Open local game if the demo is running. Otherwise follow Local setup to start the player and server.";
    }
    dialogAction(play, launch, () => {});
    for (const link of all("[data-film]")) {
      dialogAction(link, cinema, () => {
        const video = one("video", feature).cloneNode(true);
        filmError(video);
        one(".screen", cinema).replaceChildren(video);
        one(".cut video").pause();
        video.play().catch(() => { /* The native play button or transcript stays available. */ });
      });
    }
    for (const capture of all("[data-capture]")) {
      const src = capture.href;
      const description = one("img", capture)?.alt || capture.dataset.capture;
      dialogAction(capture, viewer, () => {
        const image = new Image(1280, Number(capture.dataset.height || 720));
        image.src = src;
        image.alt = description;
        one("#caption").textContent = capture.dataset.capture;
        one("#original").href = src;
        one(".screen", viewer).replaceChildren(image);
      });
    }
    for (const dialog of [cinema, viewer]) {
      dialog.addEventListener("close", () => {
        one("video", dialog)?.pause();
        one(".screen", dialog).replaceChildren();
      });
    }
  }

  // Track location at one reading line. Native fragment links always do the scrolling.
  function locationMarker() {
    if (typeof IntersectionObserver !== "function") return;
    const primary = all('#chapters a[href^="#"]');
    const stages = all(".guide a");
    const anchors = [...primary, ...stages];
    const extra = [one(".hero"), one("#treasury"), one("#technology")];
    function mark(links, id, state) {
      for (const link of links) {
        if (link.hash === "#" + id) link.setAttribute("aria-current", state);
        else link.removeAttribute("aria-current");
      }
    }
    let observer;
    function watch() {
      observer?.disconnect();
      const line = Math.round(innerHeight * .32);
      observer = new IntersectionObserver((entries, source) => {
        // A resize can deliver the previous viewport’s queued reading after the new one.
        if (source !== observer) return;
        entries.sort((a, b) => a.time - b.time);
        for (const {target, isIntersecting} of entries) {
          if (!isIntersecting) continue;
          if (target.closest(".steps")) mark(stages, target.id, "step");
          else mark(primary, ({treasury: "wallet", technology: "proof"})[target.id] ?? target.id, "location");
        }
      }, {rootMargin: `-${line}px 0px -${innerHeight - line - 1}px 0px`});
      for (const section of [...extra, ...anchors.map(link => one(link.hash))]) observer.observe(section);
    }
    // Use the first painted layout for viewport measurements.
    let queued = requestAnimationFrame(() => { queued = requestAnimationFrame(watch); });
    window.addEventListener("resize", () => {
      cancelAnimationFrame(queued);
      queued = requestAnimationFrame(watch);
    });
  }

  function transcript() {
    const video = one(".feature");
    const chapter = one(".chapter");
    const mast = one(".mast");
    filmError(video);
    for (const heading of all(".scene-head")) {
      const label = one("span", heading);
      const stamp = label.textContent;
      const [minutes, seconds] = stamp.split(":").map(Number);
      // Some cuts begin halfway through a displayed second.
      const start = Number(heading.dataset.start ?? minutes * 60 + seconds);
      const seek = document.createElement("button");
      seek.type = "button";
      seek.textContent = stamp;
      seek.setAttribute("aria-label", `Play ${one("h3", heading).textContent} at ${stamp}`);
      seek.addEventListener("click", () => {
        video.currentTime = start;
        video.focus({ preventScroll: true });
        const available = innerHeight - Math.max(0, mast.getBoundingClientRect().bottom);
        const span = video.getBoundingClientRect().bottom - chapter.getBoundingClientRect().top;
        if (span + 18 <= available) chapter.scrollIntoView({ block: "start" });
        else video.scrollIntoView({ block: "center" });
        video.play().catch(() => { /* Playback also has native controls. */ });
      });
      video.addEventListener("error", () => seek.replaceWith(label), { once: true });
      label.replaceWith(seek);
    }
  }

  if (one(".film-page")) {
    transcript();
    return;
  }
  navigation();
  pantheons();
  portraits();
  gameplay();
  dialogs();
  locationMarker();
})();
