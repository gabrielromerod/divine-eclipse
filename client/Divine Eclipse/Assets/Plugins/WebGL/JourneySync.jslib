mergeInto(LibraryManager.library, {
    JourneySync: function () {
        // The Eclipse template already persists writes through Unity's IDBFS mount.
        if (Module["autoSyncPersistentDataPath"]) return;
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
