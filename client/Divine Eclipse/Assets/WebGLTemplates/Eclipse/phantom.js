// The player selects the wallet explicitly. Never submit from the browser.
// The server broadcasts the exact deposit authorized by both signers.
(function (root) {
  "use strict";
  let channel = null, session = null, serial = 0;
  const code = (ok, value) => JSON.stringify({ok, value});
  const address = wallet => wallet?.publicKey?.toBase58() || "";
  const encode = bytes => btoa(String.fromCharCode(...bytes));
  const bytes = value => Uint8Array.from(atob(value), ch => ch.charCodeAt(0));

  function provider() {
    const local = ["localhost", "127.0.0.1"].includes(root.location.hostname);
    if (root.top !== root || !root.isSecureContext ||
        (root.location.protocol !== "https:" && !local)) return null;
    const p = root.phantom?.solana;
    return p?.isPhantom && typeof p.connect === "function" && typeof p.signMessage === "function" &&
      typeof p.signTransaction === "function" && root.solanaWeb3?.Transaction ? p : null;
  }
  function current() {
    const p = provider();
    return session && p === session.p && p.isConnected && address(p) === session.key ? session.key : "";
  }
  function clear() {
    const old = session;
    session = null;
    if (old) {
      old.p.removeListener?.("accountChanged", old.revoke);
      old.p.removeListener?.("disconnect", old.revoke);
    }
  }
  function claim(p, key) {
    clear();
    const revoke = () => {
      if (session?.p === p) clear();
    };
    session = {p, key, revoke};
    p.on?.("accountChanged", revoke);
    p.on?.("disconnect", revoke);
  }
  async function prompt(token, op, key, body) {
    const p = provider();
    if (!p) throw Error();
    if (op === 0) {
      const approved = await p.connect();
      const who = address(approved);
      if (!/^[1-9A-HJ-NP-Za-km-z]{32,44}$/.test(who) ||
          who !== address(p) || !p.isConnected || p !== provider() || channel !== token) throw Error();
      claim(p, who);
      return who;
    }
    if (!key || key !== current()) throw Error();
    const input = bytes(body);
    let result;
    if (op === 1) {
      const text = new TextDecoder().decode(input);
      if (!/^Sign in to Divine Eclipse: [0-9a-fA-F]{32} \(Solana Devnet only\)$/.test(text)) throw Error();
      const reply = await p.signMessage(input, "utf8");
      if (reply.signature?.length !== 64 || (reply.publicKey && address(reply) !== key)) throw Error();
      result = reply.signature;
    } else if (op === 2) {
      if (input.length !== 457 || input[0] !== 2) throw Error();
      const tx = root.solanaWeb3.Transaction.from(input);
      if (tx.feePayer.toBase58() !== key || tx.instructions.length !== 1 ||
          tx.signatures.length !== 2 || tx.signatures[0].signature !== null ||
          !tx.signatures[1].signature || !tx.verifySignatures(false)) throw Error();
      const signed = await p.signTransaction(tx);
      result = signed.serialize({requireAllSignatures: true, verifySignatures: true});
      if (result.length !== input.length || result[0] !== 2 ||
          input.slice(65).some((v, i) => result[i + 65] !== v)) throw Error();
    } else throw Error();
    if (channel !== token || key !== current()) throw Error();
    return encode(result);
  }
  root.DivinePhantom = Object.freeze({
    available: () => !!provider(),
    current,
    begin(op, key, body) {
      if (channel) return 0;
      const t = channel = {id: ++serial, response: null};
      prompt(t, op, key, body).then(value => {
        if (t === channel) t.response = code(true, value);
      }, () => {
        if (t === channel) t.response = code(false, "");
      });
      return t.id;
    },
    read(id) {
      if (channel?.id !== id) return code(false, "");
      const response = channel.response;
      if (response) channel = null;
      return response;
    },
    close() {
      channel = null;
      const p = session?.p;
      clear();
      if (p) Promise.resolve().then(() => p.disconnect()).catch(() => {});
    }
  });
})(window);
