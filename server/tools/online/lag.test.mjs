import test from "node:test";
import assert from "node:assert/strict";
import net from "node:net";
import {once} from "node:events";
import {createLag, schedule} from "./lag.mjs";

async function rig(profile) {
  const echo = net.createServer(s => s.pipe(s)).listen(0, "127.0.0.1");
  await once(echo, "listening");
  const lag = createLag({target: echo.address().port, ...profile}).listen(0, "127.0.0.1");
  await once(lag, "listening");
  const socket = net.connect(lag.address().port, "127.0.0.1");
  await once(socket, "connect");
  return {lag, socket, close() { socket.destroy(); lag.close(); echo.close(); }};
}

async function roundTrip(socket, text) {
  const start = performance.now();
  socket.write(text);
  let seen = "";
  while (seen.length < text.length) seen += (await once(socket, "data"))[0].toString();
  return {ms: performance.now() - start, seen};
}

test("a steady link adds the configured round trip and nothing when idle", async () => {
  const r = await rig({rtt: 0});
  try {
    assert.ok((await roundTrip(r.socket, "a")).ms < 40);
    r.lag.set({rtt: 160});
    const sample = await roundTrip(r.socket, "b");
    assert.ok(sample.ms >= 155 && sample.ms < 260, "round trip " + sample.ms);
  } finally { r.close(); }
});

test("jitter and loss delay bytes but never reorder them", async () => {
  const r = await rig({rtt: 40, jitter: .9, loss: .2, seed: 7});
  try {
    const text = Array.from({length: 60}, (_, i) => String.fromCharCode(65 + i % 26)).join("");
    const reply = new Promise(resolve => {
      let seen = "";
      r.socket.on("data", d => { seen += d; if (seen.length === text.length) resolve(seen); });
    });
    for (const letter of text) { r.socket.write(letter); await new Promise(next => setTimeout(next, 3)); }
    assert.equal(await reply, text);
    assert.ok(r.lag.stats.stalls > 0);
  } finally { r.close(); }
});

test("a lost segment holds back everything queued behind it", () => {
  const link = {due: 0, stalls: 0};
  const profile = {rtt: 100, jitter: 0, loss: 1};
  const first = schedule(link, profile, 0, () => 0);
  assert.equal(first, 50 + 200);
  profile.loss = 0;
  assert.equal(schedule(link, profile, 10, () => .5), first);
  assert.equal(schedule(link, profile, 400, () => .5), 450);
  assert.equal(link.stalls, 1);
});
