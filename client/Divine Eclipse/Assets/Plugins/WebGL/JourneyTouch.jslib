// Unity 6000.7.0f1, https://issuetracker.unity.com/issues/28227. The generated touch listener calls
// a suspending Wasm function directly. Use Emscripten's promise-aware
// call at this one site. Reuse its native touch layout and registration.
// This is a link-time change. It leaves the SDK and window.WebAssembly alone.
#if JSPI
(() => {
    const lib = LibraryManager.library;
    const register = lib.$registerTouchEventCallback.toString();
    const args = "(eventTypeId, touchEvent, userData)";
    const direct = '{{{ makeDynCall("iipp", "callbackfunc") }}}';
    const promised = '{{{ makeDynCall("iipp", "callbackfunc", true) }}}';
    const handler = "var touchEventHandlerFunc =";
    if (direct !== promised && register.includes(promised)) return;
    if (direct === promised || register.split(direct + args).length !== 2 ||
        register.split(handler).length !== 2)
        throw new Error("Review JourneyTouch.jslib against this Unity version and issue 28227.");

    // Wrap once per registration, including devices that dispatch many moves
    // per frame. A null callback unregisters the handler.
    const setup = "const sendTouch = callbackfunc && (WebAssembly['promising'] ? " +
        promised + " : " + direct + ");\n";
    // preventDefault must be synchronous. Own canvas gestures while allowing
    // the host's Play button and the browser text field to receive their taps.
    const dispatch = "((result) => result && typeof result.then === 'function' " +
        "? e.cancelable && e.target === Module['canvas'] : result)(sendTouch" + args + ")";
    lib.$registerTouchEventCallback = "=" + register.replace(handler, setup + handler)
        .replace(direct + args, dispatch);
    lib.$registerTouchEventCallback__deps.push("$getWasmTableEntry");
})();
#endif
