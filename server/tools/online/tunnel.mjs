// One temporary player URL. The API, laboratory and operator surface stay on the host.
import {spawn} from "node:child_process";
import {once} from "node:events";
import {mkdtempSync} from "node:fs";
import {tmpdir} from "node:os";
import {join} from "node:path";
import {createInterface} from "node:readline";
import {createGateway} from "./gateway.mjs";

const api=Number(process.env.DE_API_PORT||5199);
if(!Number.isInteger(api)||api<1||api>65535) throw Error("Invalid local API port");
const check=await fetch("http://127.0.0.1:"+api+"/config",{redirect:"error",signal:AbortSignal.timeout(5000)});
const config=await check.json();
if(!check.ok || config.roomSize!==4 || config.ticket!==2000000 ||
    !Array.isArray(config.modes) || !config.modes.length ||
    config.modes.some(m=>m!=="simulated"&&m!=="solana") ||
    (config.modes.includes("solana")&&config.cluster!=="devnet"))
  throw Error("Start the expected local Divine Eclipse server first");
const gate=createGateway({api,build:process.argv[2]}).listen(0,"127.0.0.1");
await once(gate,"listening");
const home=mkdtempSync(join(tmpdir(),"de-tunnel-"));
const url="http://127.0.0.1:"+gate.address().port;
const connector=spawn("cloudflared",["tunnel","--no-autoupdate","--protocol","http2","--url",url],{
  cwd:home,env:{PATH:process.env.PATH,SystemRoot:process.env.SystemRoot,HOME:home,USERPROFILE:home},
  stdio:["ignore","pipe","pipe"]
});
let host="";
const stop=()=>{
  gate.acceptHost("");
  gate.close();
  if(connector.exitCode===null&&!connector.killed)connector.kill();
};
const startup=setTimeout(()=>{console.error("No temporary hostname");stop();},45000);
for(const stream of [connector.stdout,connector.stderr]){
  createInterface({input:stream}).on("line",line=>{
    const match=line.match(/https:\/\/([a-z0-9-]+\.trycloudflare\.com)(?=\s|$)/);
    if(host || !match || connector.killed)return;
    clearTimeout(startup);
    host=match[1];
    gate.acceptHost(host);
    console.log("Temporary public player URL https://"+host+" · Ctrl+C to close");
  });
}
connector.on("error",()=>{console.error("Cannot start cloudflared");process.exitCode=1;stop();});
connector.on("close",code=>{clearTimeout(startup);gate.close();process.exitCode||=code||0;});
process.once("SIGINT",stop);
process.once("SIGTERM",stop);
