mergeInto(LibraryManager.library, {
    JourneySync: function () {
        if (Module.deSyncActive) { Module.deSyncPending = true; return; }
        function sync() {
            Module.deSyncActive = true;
            Module.deSyncPending = false;
            FS.syncfs(false, function (error) {
                Module.deSyncActive = false;
                if (error) console.error(error);
                if (Module.deSyncPending) sync();
            });
        }
        sync();
    }
});
