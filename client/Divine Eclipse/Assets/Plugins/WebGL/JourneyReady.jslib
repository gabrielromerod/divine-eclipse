mergeInto(LibraryManager.library, {
    JourneyReady: function () {
        var activate = window["journeyReady"];
        return typeof activate === "function" ? activate() : 1;
    }
});
