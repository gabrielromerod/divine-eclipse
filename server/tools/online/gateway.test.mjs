import test from "node:test";
import assert from "node:assert/strict";
import http from "node:http";
import {once} from "node:events";
import {allows,playerFile,sameOrigin} from "./routes.mjs";
import {createGateway} from "./gateway.mjs";

test("only explicitly public player routes reach the API",()=>{
  for(const [method,url] of [["GET","/config"],["GET","/matches/m77/ledger?after=5"],
    ["WS","/ws/matches/m3"],["POST","/matches/m3/contracts/c1/coop/respond"],
    ["POST","/matches/m22/leave-reviewed"],["POST","/matches/m22/payment-confirm"],["DELETE","/queue"]])assert(allows(method,url));
  for(const route of ["/operator","/operator/clock/advance","/operator/settlements","/debug",
    "/me/dev-mode","/api/../operator","/ws/matches/m4?q=x","/matches/m29/../operator",
    "/config#x","//operator","/matches/%2e%2e/operator","/auth/check","/lab/bots"])
    for(const verb of ["GET","POST","WS","DELETE"])assert(!allows(verb,route));
  assert(!allows("GET","/matches/m22/leave-reviewed"));
  assert(!allows("POST","/matches/m22/leave-reviewed/replay"));
  assert(!allows("POST","/config"));assert(!allows("GET","/queue"));
});

test("the player file allowlist excludes secrets, source and traversal",()=>{
  assert.equal(playerFile("/"),"index.html");
  assert.equal(playerFile("/StreamingAssets/UnityServicesProjectConfiguration.json"),"StreamingAssets/UnityServicesProjectConfiguration.json");
  assert.equal(playerFile("/StreamingAssets/anything-else.json"), null);
  assert.equal(playerFile("/Build/JourneyWeb.framework.js.br"),"Build/JourneyWeb.framework.js.br");
  for(const path of ["/Build/../appsettings.json","/server/secrets/a.json","/.env","/Build/test.wasm.bak",
    "/etc","/TemplateData/.DS_Store","/Build/secret.js","//index.html","/%2e%2e/"])
    assert.equal(playerFile(path),null);
});

test("the tunnel host is explicit and cross-site upgrades are forbidden",()=>{
  const host="example.trycloudflare.com";
  const req={headers:{host,origin:"https://"+host}};
  assert(!sameOrigin(req,8174,""));assert(sameOrigin(req,8174,host));
  req.headers.origin="https://example.invalid";assert(!sameOrigin(req,8174,host));
  delete req.headers.origin;assert(sameOrigin(req,8174,host));
  req.headers["x-operator-key"]="test";assert(!sameOrigin(req,8174,host));
  assert.throws(()=>createGateway({host:"invalid.example"}));
});

test("a loopback origin gets just the player request and the gateway blocks redirects",async t=>{
  let calls=0;
  const fixture=http.createServer((req,res)=>{
    calls++;
    if(req.url==="/countries"){res.writeHead(307,{Location:"https://example.invalid"});return res.end();}
    res.setHeader("content-type","application/json");
    res.end(JSON.stringify({auth:!!req.headers.authorization,hasCookie:!!req.headers.cookie}));
  }).listen(0,"127.0.0.1");
  await once(fixture,"listening");
  const gateway=createGateway({api:fixture.address().port}).listen(0,"127.0.0.1");
  await once(gateway,"listening");t.after(()=>{gateway.close();fixture.close();});
  const base="http://127.0.0.1:"+gateway.address().port;
  const got=await fetch(base+"/me",{headers:{Authorization:"Bearer TEST",Cookie:"fixture=ignored"}});
  assert.deepEqual(await got.json(),{auth:true,hasCookie:false});
  assert.equal((await fetch(base+"/countries")).status,502);
  assert.equal((await fetch(base+"/operator/logs")).status,404);
  assert.equal((await fetch(base+"/config",{headers:{"X-Operator-Key":"test"}})).status,403);
  assert.equal((await fetch(base+"/config",{headers:{Origin:"https://other.invalid"}})).status,403);
  assert.equal((await fetch(base+"/queue",{method:"POST",body:"X".repeat(16385)})).status,413);
  assert.equal(calls,2);
});
