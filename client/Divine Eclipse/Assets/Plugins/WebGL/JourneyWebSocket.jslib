mergeInto(LibraryManager.library, {
    JourneyOpen: function(ptr) {
        var list = Module.journeySockets || (Module.journeySockets = { next: 0 });
        var id = ++list.next;
        var s = new WebSocket(UTF8ToString(ptr));
        var events = [];
        s.onmessage = function(e) {
            var raw=e.data;
            // Only a ping reply is inspected. Its type leads the message, so frames are not searched.
            if(raw.charCodeAt(9)===65 && raw.lastIndexOf('{"type":"Acked"',0)===0 && list[id]){
                var reply=JSON.parse(raw);
                if(reply.seq===list[id].seq){
                    reply.browserMs=performance.now()-list[id].sent;
                    raw=JSON.stringify(reply);
                }
            }
            var stream=list[id];
            if(!stream || s.readyState!==1)return;
            // Never skip deltas. Resume from a fresh server snapshot on overload.
            if(events.length-stream.head>=256 || stream.units+raw.length>1048576){
                s.onmessage=null;
                events.length=stream.head=stream.units=0;
                s.close(4001,"Resume required");
                return;
            }
            stream.units+=raw.length;
            events.push(raw);
        };
        list[id] = { socket: s, pending: events, units: 0, head: 0 };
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
            if(raw.lastIndexOf('{"type":"Ack"',0)===0){
                r.seq=JSON.parse(raw).seq;
                r.sent=performance.now();
            }
            r.socket.send(raw);
        }
    },
    JourneyRead: function(id) {
        var r = Module.journeySockets[id];
        if (!r || r.head >= r.pending.length) return 0;
        // Reading by index keeps a backlog after a hidden tab from shifting the whole array per message.
        var raw = r.pending[r.head];
        r.pending[r.head++] = null;
        r.units-=raw.length;
        if(r.head>=256 && r.head<r.pending.length){
            r.pending.splice(0,r.head);
            r.head=0;
        }
        if (r.head === r.pending.length) { r.pending.length = 0; r.head = 0; }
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
