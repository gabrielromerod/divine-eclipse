mergeInto(LibraryManager.library, {
    DEPhantomAvailable: function() {
        return window.DivinePhantom && window.DivinePhantom.available() ? 1 : 0;
    },
    DEPhantomBegin: function(kind, account, data) {
        return window.DivinePhantom.begin(kind, UTF8ToString(account), UTF8ToString(data));
    },
    DEPhantomRead: function(id) {
        var text = id === 0 ? window.DivinePhantom.current() : window.DivinePhantom.read(id);
        if (!text) return 0;
        var size = lengthBytesUTF8(text) + 1;
        var result = _malloc(size);
        stringToUTF8(text, result, size);
        return result;
    },
    DEPhantomClose: function() {
        if (window.DivinePhantom) window.DivinePhantom.close();
    }
});
