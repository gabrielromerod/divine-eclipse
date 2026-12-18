// Only the player surface. Do not route by first path component or forward arbitrary headers.
const rules = {
  GET: [
    /^\/(?:config|countries|shop|catalog\/(?:armor|plates)|me(?:\/stats)?)$/,
    /^\/rankings\/(?:players|countries|pantheons)(?:\?take=\d{1,3})?$/,
    /^\/stake-quote\?amount=\d{1,9}$/,
    /^\/matches\/m\d+(?:\/(?:armor|champions|checkpoints|contracts|loot|proof|relic|result|settlement|shop|ledger(?:\?after=\d+)?))?$/,
  ],
  POST: [
    /^\/(?:auth\/(?:challenge|verify)|me\/faucet|queue)$/,
    /^\/matches\/m\d+\/(?:armor\/buy|leave(?:-reviewed)?|loadout|payment-(?:confirm|intent)|pick)$/,
    /^\/matches\/m\d+\/contracts\/c\d+\/(?:accept|coop\/(?:propose|respond))$/,
  ],
  PUT: [/^\/me\/profile$/],
  DELETE: [/^\/queue$/],
  WS: [/^\/ws\/matches\/m\d+$/],
};

export function allows(method, url) {
  return url.length < 256 && Object.hasOwn(rules,method) && rules[method].some(pattern=>pattern.test(url));
}

export function sameOrigin(req, port, publicHost) {
  const host=req.headers.host;
  const local=host==="127.0.0.1:"+port || host==="localhost:"+port;
  if(!local && (!publicHost || host!==publicHost)) return false;
  if(Object.hasOwn(req.headers,"x-operator-key")) return false;
  const origin=req.headers.origin;
  return origin===undefined || origin===(local?"http://":"https://")+host;
}

export function playerFile(raw) {
  const name=raw.split("?")[0];
  if(name==="/")return "index.html";
  if(name==="/StreamingAssets/UnityServicesProjectConfiguration.json")return name.slice(1);
  if(/^\/(?:index\.html|phantom\.js|TemplateData\/(?:Cinzel\.ttf|cinzel-OFL\.txt|solana-web3(?:\.js|-LICENSE\.txt)))$/.test(name))
    return name.slice(1);
  if(/^\/Build\/[a-zA-Z0-9_-]+\.(?:data|wasm|framework\.js|loader\.js)(?:\.(?:br|gz))?$/.test(name))
    return name.slice(1);
  return null;
}
