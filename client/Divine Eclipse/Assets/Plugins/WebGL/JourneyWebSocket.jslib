mergeInto(LibraryManager.library, {
    JourneyOpen: function(ptr) {
        var list = Module.journeySockets || (Module.journeySockets = { next: 0 });
        var id = ++list.next;
        var s = new WebSocket(UTF8ToString(ptr));
        var events = [];
        s.onmessage = function(e) {
            var raw=e.data;
            if(raw.indexOf('"type":"Acked"')>=0 && list[id]){
                var reply=JSON.parse(raw);
                if(reply.seq===list[id].seq){
                    reply.browserMs=performance.now()-list[id].sent;
                    raw=JSON.stringify(reply);
                }
            }
            events.push(raw);
        };
        list[id] = { socket: s, pending: events };
        return id;
    },
    JourneyState: function(id) {
        var r = Module.journeySockets && Module.journeySockets[id];
        return r ? r.socket.readyState : 3;
    },
    JourneySend: function(id, ptr) {
        var r = Module.journeySockets[id];
        if (r && r.socket.readyState === 1) {
            var raw=UTF8ToString(ptr);
            if(raw.indexOf('"type":"Ack"')>=0){
                r.seq=JSON.parse(raw).seq;
                r.sent=performance.now();
            }
            r.socket.send(raw);
        }
    },
    JourneyRead: function(id) {
        var r = Module.journeySockets[id];
        if (!r || !r.pending.length) return 0;
        var raw = r.pending.shift();
        var size = lengthBytesUTF8(raw) + 1;
        var ptr = _malloc(size);
        stringToUTF8(raw, ptr, size);
        return ptr;
    },
    JourneyClose: function(id) {
        var r = Module.journeySockets[id];
        if (r) { r.socket.close(); delete Module.journeySockets[id]; }
    }
});
