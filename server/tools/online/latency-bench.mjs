// Measure what one player sees over a shaped loopback link. The real 30 Hz server loop runs unchanged.
// Usage: node latency-bench.mjs <label> <out.csv> [seconds per condition] [resume options as JSON]
// It reports network round trip separately from the delay before the server's own result is visible.
import {createLag} from "./lag.mjs";
import {Player, until} from "./network.mjs";
import {spawn, execFileSync} from "node:child_process";
import {once} from "node:events";
import {createServer} from "node:net";
import {mkdtempSync, openSync, writeFileSync, existsSync, readFileSync} from "node:fs";
import {join, dirname, resolve} from "node:path";
import {tmpdir} from "node:os";
import {fileURLToPath} from "node:url";
import {setTimeout as delay} from "node:timers/promises";

const here = dirname(fileURLToPath(import.meta.url));
const [label = "run", out = "latency.csv", secondsText = "25", optionsText = '{"compact":true}'] = process.argv.slice(2);
const seconds = Number(secondsText), resumeOptions = JSON.parse(optionsText);
const dll = resolve(here, "../../src/Divine.Api/bin/Release/net10.0/Divine.Api.dll");
if (!existsSync(dll)) throw Error("Build the API in Release first: " + dll);
const dotnet = process.env.DOTNET || "dotnet";
const rtts = (process.env.BENCH_RTTS || "50,100,150,200,250").split(",").map(Number);
const conditions = [["steady", 0, 0], ["jitter", .15, 0], ["jitter+loss", .15, .02]];

async function freePort() {
  const probe = createServer().listen(0, "127.0.0.1");
  await once(probe, "listening");
  const port = probe.address().port;
  probe.close();
  return port;
}
const pick = (list, q) => list.length ? list.slice().sort((a, b) => a - b)[Math.min(list.length - 1, Math.floor(list.length * q))] : NaN;
const mean = list => list.length ? list.reduce((a, b) => a + b, 0) / list.length : NaN;
const show = v => Number.isFinite(v) ? v.toFixed(1) : "";
// Processor seconds used so far by the API process, as reported by ps (m:ss.ss or h:mm:ss).
function cpuSeconds(pid) {
  const parts = execFileSync("ps", ["-o", "time=", "-p", String(pid)]).toString().trim().split(":").map(Number);
  return parts.reduce((total, part) => total * 60 + part, 0);
}

async function start(dir) {
  const port = await freePort();
  const log = openSync(join(dir, "api.log"), "w", 0o600);
  const server = spawn(dotnet, [dll], {cwd: dir, stdio: ["ignore", log, log], env: {
    PATH: process.env.PATH, HOME: dir, DOTNET_ROOT: process.env.DOTNET_ROOT, DOTNET_CLI_TELEMETRY_OPTOUT: "1",
    DIVINE_HOST: "127.0.0.1", DIVINE_PORT: String(port), Database: "Data Source=" + join(dir, "bench.db"),
    Clock: "system", BotFillSeconds: "0", ZeroBotStakes: "true", LogLevel: process.env.BENCH_LOG || "Warning", ...benchEnv()}});
  await until(() => fetch(`http://127.0.0.1:${port}/config`).then(r => r.ok).catch(() => false), "API did not start", 30);
  return {server, port, log: join(dir, "api.log")};
}
// Forward only explicit netcode switches, so a flag can be measured on and off.
function benchEnv() {
  return Object.fromEntries(Object.entries(process.env).filter(([k]) => k.startsWith("Netcode__")));
}

async function join4(base, wallet) {
  const p = new Player(base, wallet, "simulated", "easy");
  await p.login(async c => "dev:" + wallet + ":" + c);
  await p.api("/me/faucet", {});
  p.id = (await p.api("/queue", {mode: "simulated", stake: 0, difficulty: "easy", fillBots: true})).matchId;
  await p.room();
  await p.api(p.url + "/pick", {champion: "Zeus"}).catch(() => {});
  await p.api(p.url + "/loadout", {pieces: [0, 0, 0]});
  const intent = await p.api(p.url + "/payment-intent", {});
  await p.api(p.url + "/payment-confirm", {signature: "sim:" + intent.reference});
  return p;
}

// Keeps the same picture of the room that Unity keeps: full frames replace it, deltas patch rows by id.
function watch(p) {
  const view = {units: [], you: null, step: 0, frames: [], bytesDown: 0, messagesDown: 0, bytesUp: 0, messagesUp: 0,
    acks: new Map(), rtt: [], events: [], listeners: new Set(), welcome: null};
  p.ws.addEventListener("message", e => {
    const at = performance.now();
    view.bytesDown += e.data.length; view.messagesDown++;
    const m = JSON.parse(e.data);
    if (m.type === "Welcome") view.welcome = m;
    if (m.type === "Acked" && view.acks.has(m.seq)) { view.rtt.push(at - view.acks.get(m.seq)); view.acks.delete(m.seq); }
    if (m.type !== "Snapshot") return;
    if (!m.delta) view.units = [];
    for (const row of m.units) {
      // Protocol 2 rows carry only the groups named in f. Rows of the first protocol are whole.
      if (m.v >= 2) view.units[row.id] = row.f & 64 ? {...row, masked: true} : row.f === 63 ? row : {...view.units[row.id], ...row};
      else view.units[row.id] = row;
    }
    view.you = m.you ? {...view.you, ...m.you} : view.you;
    // Protocol 2 sends cooldowns only when one changes, so they are counted down here as Unity does.
    if (m.v >= 2 && m.you?.cooldowns) view.readyAt = m.you.cooldowns.map(left => at + left * 1000);
    view.step = m.step;
    view.frames.push(at);
    for (const event of m.events || []) view.events.push({at, ...event});
    for (const listener of view.listeners) listener(at, m);
  });
  view.send = row => { const text = JSON.stringify(row); view.bytesUp += text.length; view.messagesUp++; p.ws.send(text); };
  view.me = () => view.you ? view.units[view.you.unit] : null;
  return view;
}

async function measure(view, lag, rtt, jitter, loss, pid) {
  lag.set({rtt, jitter, loss});
  await delay(Math.max(400, rtt * 3));
  const mark = {frames: view.frames.length, rtt: view.rtt.length, events: view.events.length, down: view.bytesDown,
    messagesDown: view.messagesDown, up: view.bytesUp, messagesUp: view.messagesUp, stalls: lag.stats.stalls};
  const moves = [], casts = [], hits = [], cpu = cpuSeconds(pid);
  let probe = 0, seq = 0, toward = true, pendingMove = null, pendingCast = null, lastPosition = null, commands = 0;
  const listener = (at, frame) => {
    const me = view.me();
    if (!me || me.x == null) return;
    if (pendingMove && lastPosition) {
      const dot = (me.x - lastPosition.x) * pendingMove.dx + (me.z - lastPosition.z) * pendingMove.dz;
      if (dot > .01) { moves.push(at - pendingMove.at); pendingMove = null; }
    }
    lastPosition = {x: me.x, z: me.z};
    for (const event of frame.events || []) {
      if (pendingCast && event.kind === "Start" && event.unit === me.id && event.slot === pendingCast.slot) {
        casts.push(at - pendingCast.at); pendingCast.started = true;
      }
      if (pendingCast?.started && event.kind === "Damage" && event.other === me.id && !pendingCast.hit) {
        hits.push(at - pendingCast.at); pendingCast.hit = true;
      }
    }
  };
  view.listeners.add(listener);
  const end = performance.now() + seconds * 1000;
  let nextAck = 0, nextMove = 0;
  while (performance.now() < end) {
    const now = performance.now(), me = view.me();
    if (now >= nextAck) { nextAck = now + 500; view.acks.set(++probe + 100000, now); view.send({type: "Ack", seq: probe + 100000}); }
    if (me && me.alive && me.x != null) {
      const length = Math.hypot(me.x, me.z) || 1;
      const center = {dx: -me.x / length, dz: -me.z / length};
      if (now >= nextMove) {
        nextMove = now + 1500; toward = !toward;
        const dir = toward ? center : {dx: -center.dx, dz: -center.dz};
        pendingMove = {at: now, ...dir};
        view.send({type: "Input", mx: dir.dx, mz: dir.dz, seq: ++seq});
      }
      const cool = slot => view.readyAt ? now >= view.readyAt[slot] + 50 : view.you?.cooldowns?.[slot] <= 0;
      const ready = slot => cool(slot) && (view.you.unlocked?.[slot] ?? slot < 2);
      if ((!pendingCast || now - pendingCast.at > 1500) && me.slot < 0) {
        const rival = view.units.find(u => u && !u.masked && u.alive && u.id !== me.id && u.x != null && Math.hypot(u.x - me.x, u.z - me.z) < 6);
        const slot = rival && ready(0) ? 0 : ready(1) ? 1 : -1;
        if (slot >= 0) {
          const aim = rival && slot === 0 ? rival : {x: me.x + center.dx * 4, z: me.z + center.dz * 4};
          pendingCast = {at: now, slot};
          view.send({type: slot ? "Ability" : "Attack", slot, tick: view.step, x: aim.x, z: aim.z, assist: slot === 0, c: ++commands});
        }
      }
    }
    await delay(8);
  }
  view.listeners.delete(listener);
  const gaps = [];
  for (let i = mark.frames + 1; i < view.frames.length; i++) gaps.push(view.frames[i] - view.frames[i - 1]);
  const acks = view.rtt.slice(mark.rtt);
  return {ackP50: pick(acks, .5), ackP95: pick(acks, .95), snapshotHz: gaps.length / seconds, gapMean: mean(gaps), gapP95: pick(gaps, .95),
    gapMax: Math.max(...gaps), downBytes: (view.bytesDown - mark.down) / seconds, downMessages: (view.messagesDown - mark.messagesDown) / seconds,
    upBytes: (view.bytesUp - mark.up) / seconds, upMessages: (view.messagesUp - mark.messagesUp) / seconds,
    moveP50: pick(moves, .5), moveP95: pick(moves, .95), moveN: moves.length, castP50: pick(casts, .5), castP95: pick(casts, .95),
    castN: casts.length, hitP50: pick(hits, .5), hitN: hits.length, stalls: lag.stats.stalls - mark.stalls,
    serverCpu: (cpuSeconds(pid) - cpu) / seconds * 100};
}

const columns = ["label", "rttSet", "condition", "champion", "ackP50", "ackP95", "snapshotHz", "gapMean", "gapP95", "gapMax", "downBytes",
  "downMessages", "upBytes", "upMessages", "moveP50", "moveP95", "moveN", "castP50", "castP95", "castN", "hitP50", "hitN", "stalls", "serverCpu"];
const rows = [columns.join(",")];
for (const rtt of rtts) {
  const dir = mkdtempSync(join(tmpdir(), "divine-latency-"));
  const {server, port, log} = await start(dir);
  const lag = createLag({target: port}).listen(0, "127.0.0.1");
  await once(lag, "listening");
  try {
    const p = await join4("http://127.0.0.1:" + lag.address().port, "bench-" + rtt);
    await p.resume(() => {}, resumeOptions);
    const view = watch(p);
    await until(() => view.me()?.x != null, "No snapshot with the player's unit", 100);
    for (const [name, jitter, loss] of conditions) {
      const r = await measure(view, lag, rtt, jitter, loss, server.pid);
      const champion = view.me()?.name ?? "";
      rows.push([label, rtt, name, champion, ...columns.slice(4).map(c => Number.isInteger(r[c]) ? r[c] : show(r[c]))].join(","));
      console.log(rows.at(-1));
    }
    lag.set({rtt: 0, jitter: 0, loss: 0});
    view.send({type: "Leave"});
    await delay(200);
    await p.close().catch(() => {});
  } finally {
    lag.close();
    if (server.exitCode === null) { const stopped = once(server, "exit"); server.kill("SIGTERM"); await stopped; }
    // With BENCH_LOG=Information the API writes its realtime counters every ten seconds.
    for (const line of readFileSync(log, "utf8").split("\n")) if (line.includes("passes=")) console.log("# counters", rtt, line.slice(line.indexOf("passes=")));
  }
}
writeFileSync(out, rows.join("\n") + "\n");
console.log("Wrote", out);
