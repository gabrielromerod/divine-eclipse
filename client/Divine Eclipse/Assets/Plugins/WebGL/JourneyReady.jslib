mergeInto(LibraryManager.library, {
    JourneyFilm: function (command, captions, volume) {
        var player = window["journeyFilm"];
        return typeof player === "function" ? player(command, captions, volume) : 0;
    },
    JourneyReady: function () {
        var activate = window["journeyReady"];
        return typeof activate === "function" ? activate() : 1;
    }
});
