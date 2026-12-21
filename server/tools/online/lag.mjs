// Loopback-only link shaper for latency tests. It forwards bytes between a client and the local API
// with a chosen round trip, jitter and loss. WebSocket runs on TCP, so order is always preserved:
// jitter can only delay, and a lost segment stalls everything queued behind it until it is resent.
import net from "node:net";

function random(seed) {
  let a = seed >>> 0;
  return () => {
    a = (a + 0x6D2B79F5) >>> 0;
    let t = Math.imul(a ^ (a >>> 15), a | 1);
    t ^= t + Math.imul(t ^ (t >>> 7), t | 61);
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}

// One direction of one connection. Returns the delivery time of the next chunk.
export function schedule(link, profile, now, roll) {
  const oneWay = profile.rtt / 2;
  let at = now + oneWay * (1 + (roll() * 2 - 1) * profile.jitter);
  // Fast retransmit needs later segments to arrive first. Model it as one extra round trip, never under 200 ms.
  if (profile.loss > 0 && roll() < profile.loss) { at += Math.max(200, profile.rtt + 100); link.stalls++; }
  link.due = Math.max(link.due, at);
  return link.due;
}

export function createLag({target, rtt = 0, jitter = 0, loss = 0, seed = 1} = {}) {
  const profile = {rtt, jitter, loss};
  const roll = random(seed);
  const stats = {stalls: 0, up: 0, down: 0};
  const server = net.createServer(client => {
    const upstream = net.connect(target, "127.0.0.1");
    for (const s of [client, upstream]) { s.setNoDelay(true); s.on("error", () => { client.destroy(); upstream.destroy(); }); }
    const pipe = (from, to, key) => {
      const link = {due: 0, stalls: 0};
      // One queue and one timer per direction. Separate timers could fire out of order.
      const queue = [];
      let timer = null, ended = false;
      const drain = () => {
        timer = null;
        while (queue.length && queue[0].at <= performance.now() + .5) {
          const {chunk} = queue.shift();
          if (!to.destroyed) to.write(chunk);
        }
        if (queue.length) timer = setTimeout(drain, queue[0].at - performance.now());
        else if (ended) to.destroy();
      };
      from.on("data", chunk => {
        stats[key] += chunk.length;
        const before = link.stalls;
        queue.push({chunk, at: schedule(link, profile, performance.now(), roll)});
        stats.stalls += link.stalls - before;
        if (!timer) drain();
      });
      from.on("close", () => { ended = true; if (!timer) drain(); });
    };
    pipe(client, upstream, "up");
    pipe(upstream, client, "down");
  });
  server.set = next => Object.assign(profile, next);
  server.stats = stats;
  server.profile = profile;
  return server;
}

if (process.argv[1] && import.meta.url === new URL("file://" + process.argv[1]).href) {
  const [target, port, rtt = 150, jitter = 0, loss = 0] = process.argv.slice(2).map(Number);
  if (!target || !port) throw Error("Usage: node lag.mjs <api port> <listen port> [rtt ms] [jitter 0-1] [loss 0-1]");
  createLag({target, rtt, jitter, loss}).listen(port, "127.0.0.1",
    () => console.log(`Lag relay 127.0.0.1:${port} -> ${target}, ${rtt} ms round trip, jitter ${jitter}, loss ${loss}`));
}
