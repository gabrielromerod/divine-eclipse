// The player selects the wallet explicitly. Never submit from the browser.
// The server broadcasts the exact deposit authorized by both signers.
(function (root) {
  "use strict";
  let channel = null, session = null, serial = 0;
  const code = (ok, value) => JSON.stringify({ok, value});
  const address = wallet => wallet?.publicKey?.toBase58() || "";
  const encode = bytes => btoa(String.fromCharCode(...bytes));
  const bytes = value => Uint8Array.from(atob(value), ch => ch.charCodeAt(0));

  const scope = "solana:EtWTRABZaYq6iMfeYKouRu166VU2xqa1";
  let installed = false, client;
  if (root.addEventListener && root.top === root && root.isSecureContext) {
    root.addEventListener("eip6963:announceProvider", event => {
      if (event.detail?.info?.rdns === "io.metamask") installed = true;
    });
    root.dispatchEvent(new Event("eip6963:requestProvider"));
  }
  const hasMeta = () => installed && typeof root.createEclipseMetaMaskClient === "function";
  function devnetAddress(info) {
    const grant = info?.sessionScopes?.[scope];
    if (grant?.accounts?.length !== 1 || !grant.methods?.includes("signMessage") ||
        !grant.methods.includes("signTransaction")) return "";
    const id = grant.accounts[0];
    return id.startsWith(scope+":") ? id.slice(scope.length+1) : "";
  }
  function signatureBytes(value) {
    // MetaMask returns a base58 Ed25519 signature. Reject truncated or padded data.
    if (typeof value !== "string" || value.length > 88 || !value.length) throw Error();
    let number = 0n;
    for (const char of value) {
      const digit = "123456789ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz".indexOf(char);
      if (digit < 0) throw Error();
      number = number * 58n + BigInt(digit);
    }
    const result = new Uint8Array(64);
    let i = 64;
    while (number && i) {
      result[--i] = Number(number & 255n);
      number >>= 8n;
    }
    if (number || i !== value.match(/^1*/)[0].length) throw Error();
    return result;
  }
  function secure() {
    const local = ["localhost","127.0.0.1"].includes(root.location.hostname);
    return root.top === root && root.isSecureContext && !!root.solanaWeb3?.Transaction &&
      (root.location.protocol === "https:" || local);
  }
  async function choose(token) {
    const dialog = root.document?.getElementById("wallet-choice");
    if (!dialog) return hasMeta() && !provider() ? "metamask" : "phantom";
    dialog.querySelector('[value="metamask"]').disabled = !hasMeta();
    dialog.querySelector('[value="phantom"]').disabled = !provider();
    dialog.returnValue = "";
    return new Promise(resolve => {
      dialog.addEventListener("close", () => resolve(dialog.returnValue), {once:true});
      token.dismiss = () => dialog.close("cancel");
      dialog.showModal();
    });
  }
  async function connectMeta(token) {
    client ??= root.createEclipseMetaMaskClient();
    const info = await client.createSession({
      optionalScopes:{[scope]:{methods:["signMessage","signTransaction"],notifications:[]}}
    });
    const key = devnetAddress(info);
    if (!key || new root.solanaWeb3.PublicKey(key).toBase58() !== key ||
        devnetAddress(await client.getSession()) !== key || channel !== token) throw Error();
    clear();
    const record = session = {key,meta:true};
    record.off = client.onNotification(event => {
      if (session === record && event.method === "wallet_sessionChanged" &&
          devnetAddress(event.params) !== key) clear();
    });
    return key;
  }
  async function invoke(token, method, params) {
    const active = session;
    async function check() {
      if (devnetAddress(await client.getSession()) !== active.key || active !== session ||
          channel !== token || !secure()) {
        if (active === session) clear();
        throw Error();
      }
    }
    await check();
    const reply = await client.invokeMethod({scope,request:{method,
      params:{account:{address:active.key}, ...params}}});
    await check();
    return reply;
  }

  function provider() {
    if (!secure()) return null;
    const p = root.phantom?.solana;
    return p?.isPhantom && typeof p.connect === "function" && typeof p.signMessage === "function" &&
      typeof p.signTransaction === "function" && root.solanaWeb3?.Transaction ? p : null;
  }
  function current() {
    if (session?.meta) return secure() && hasMeta() ? session.key : "";
    const p = provider();
    return session && p === session.p && p.isConnected && address(p) === session.key ? session.key : "";
  }
  function clear() {
    const old = session;
    session = null;
    if (old?.meta) old.off?.();
    else if (old) {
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
    if (!secure()) throw Error();
    if (op === 0) {
      const choice = await choose(token);
      if (channel !== token || !secure()) throw Error();
      if (choice === "metamask" && hasMeta()) return connectMeta(token);
      const p = provider();
      if (choice !== "phantom" || !p) throw Error();
      const approved = await p.connect();
      const who = address(approved);
      if (!/^[1-9A-HJ-NP-Za-km-z]{32,44}$/.test(who) ||
          who !== address(p) || !p.isConnected || p !== provider() || channel !== token) throw Error();
      claim(p, who);
      return who;
    }
    if (!key || key !== current()) throw Error();
    const {p,meta} = session;
    const input = bytes(body);
    let result;
    if (op === 1) {
      const text = new TextDecoder().decode(input);
      if (!/^Sign in to Divine Eclipse: [0-9a-fA-F]{32} \(Solana Devnet only\)$/.test(text)) throw Error();
      if (meta) {
        const reply = await invoke(token,"signMessage",{message:body});
        if (reply.signedMessage !== body) throw Error();
        result = signatureBytes(reply.signature);
      } else {
        const reply = await p.signMessage(input, "utf8");
        if (reply.signature?.length !== 64 || (reply.publicKey && address(reply) !== key)) throw Error();
        result = reply.signature;
      }
    } else if (op === 2) {
      if (input.length !== 457 || input[0] !== 2) throw Error();
      const tx = root.solanaWeb3.Transaction.from(input);
      if (tx.feePayer.toBase58() !== key || tx.instructions.length !== 1 ||
          tx.signatures.length !== 2 || tx.signatures[0].signature !== null ||
          !tx.signatures[1].signature || !tx.verifySignatures(false)) throw Error();
      const signed = meta
        ? root.solanaWeb3.Transaction.from(bytes((await invoke(token,"signTransaction",{scope,transaction:body})).signedTransaction))
        : await p.signTransaction(tx);
      result = signed.serialize({requireAllSignatures: true, verifySignatures: true});
      if (result.length !== input.length || result[0] !== 2 ||
          input.slice(65).some((v, i) => result[i + 65] !== v)) throw Error();
    } else throw Error();
    if (channel !== token || key !== current()) throw Error();
    return encode(result);
  }
  root.DivinePhantom = Object.freeze({
    available: () => secure() && (!!provider() || hasMeta()),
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
      channel?.dismiss?.();
      channel = null;
      const p = session?.p;
      clear();
      if (p) Promise.resolve().then(() => p.disconnect()).catch(() => {});
    }
  });
})(window);
