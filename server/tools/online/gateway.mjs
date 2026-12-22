// Node 24. Private API on loopback. Point a temporary HTTPS/WSS tunnel only at this listener.
import http from "node:http";
import {readFileSync,createReadStream,realpathSync,statSync} from "node:fs";
import {extname,join,sep} from "node:path";
import {pathToFileURL} from "node:url";
import {allows,playerFile,sameOrigin} from "./routes.mjs";

const mime={".html":"text/html; charset=utf-8",".wasm":"application/wasm",".js":"application/javascript",
  ".json":"application/json",".data":"application/octet-stream",".txt":"text/plain",".ttf":"font/ttf"};
function sendFile(root, file, req, res) {
  let path, size;
  try{
    if(!root)throw Error();
    path=realpathSync(join(root,file));
    if(!path.startsWith(root+sep))throw Error();
    size=statSync(path).size;
  }catch{return res.writeHead(404).end();}
  const enc={".br":"br",".gz":"gzip"}[extname(file)];
  if(enc)res.setHeader("Content-Encoding",enc);
  res.setHeader("Content-Type",mime[extname(file.replace(/\.(?:br|gz)$/,""))]);
  res.setHeader("Content-Length",size);
  if(req.method==="HEAD")return res.end();
  const stream=createReadStream(path);
  res.on("close",()=>stream.destroy());
  stream.on("error",()=>res.destroy()).pipe(res);
}
function relay(req,socket,head,port){
  const h=req.headers;
  if(req.method!=="GET"||h.upgrade?.toLowerCase()!=="websocket"||h["sec-websocket-version"]!=="13"||
     !/^[A-Za-z0-9+/]{22}==$/.test(h["sec-websocket-key"]||""))return socket.destroy();
  const upstream=http.request({host:"127.0.0.1",port,path:req.url,agent:false,headers:{
    Connection:"Upgrade",Upgrade:"websocket","Sec-WebSocket-Key":h["sec-websocket-key"],"Sec-WebSocket-Version":"13"
  }});
  socket.once("error",()=>socket.destroy());
  socket.once("close",()=>upstream.destroy());
  upstream.setTimeout(10000,()=>upstream.destroy());
  upstream.on("error",()=>socket.destroy());
  upstream.on("response",r=>{r.resume();socket.destroy();});
  upstream.on("upgrade",(r,peer,bytes)=>{
    if(socket.destroyed||r.statusCode!==101){peer.destroy();return socket.destroy();}
    peer.setTimeout(0);
    // Small realtime messages must not wait for Nagle's algorithm on either leg.
    peer.setNoDelay(true);socket.setNoDelay(true);
    socket.write("HTTP/1.1 101 Switching Protocols\r\nConnection: Upgrade\r\nUpgrade: websocket\r\n"+
      "Sec-WebSocket-Accept: "+r.headers["sec-websocket-accept"]+"\r\n\r\n");
    if(bytes.length)socket.write(bytes);
    if(head.length)peer.write(head);
    peer.once("error",()=>socket.destroy());
    peer.once("close",()=>socket.destroy());
    socket.once("close",()=>peer.destroy());
    peer.pipe(socket).pipe(peer);
  });
  upstream.end();
}

export function createGateway({api=5199,build="",host=""}={}) {
  function acceptHost(value) {
    if(value && value!=="solareclipse.website" && !/^[a-z0-9-]+\.trycloudflare\.com$/.test(value))throw Error("Unexpected public host");
    host=value;
  }
  acceptHost(host);
  const root=build?realpathSync(build):"";
  if(root)statSync(join(root,"index.html"));
  const server=http.createServer({requestTimeout:20000,headersTimeout:10000},async(req,res)=>{
    res.setHeader("Cache-Control","no-store");
    res.setHeader("X-Content-Type-Options","nosniff");
    res.setHeader("X-Frame-Options","DENY");
    res.setHeader("Referrer-Policy","no-referrer");
    if(!sameOrigin(req,server.address().port,host))return res.writeHead(403).end();
    const file=playerFile(req.url);
    if(file&&["GET","HEAD"].includes(req.method))return sendFile(root,file,req,res);
    if(!allows(req.method,req.url)||req.method==="WS")return res.writeHead(404).end();
    const headers={};
    if(req.headers.authorization)headers.authorization=req.headers.authorization;
    let length=0, chunks=[];
    try{
      for await(const part of req){
        length+=part.length;
        if(length>16384)return res.writeHead(413).end();
        chunks.push(part);
      }
      if(length){headers["content-type"]="application/json";headers["content-length"]=length;}
      const upstream=http.request({host:"127.0.0.1",port:api,path:req.url,method:req.method,headers},r=>{
        if(r.statusCode>=300&&r.statusCode<400){r.resume();return res.writeHead(502).end();}
        res.setHeader("Content-Type",r.headers["content-type"]||"application/json");
        res.writeHead(r.statusCode);
        r.on("error",()=>res.destroy()).pipe(res);
      });
      upstream.setTimeout(16000,()=>upstream.destroy());
      upstream.on("error",()=>res.headersSent?res.destroy():res.writeHead(502).end());
      res.on("close",()=>upstream.destroy());
      upstream.end(Buffer.concat(chunks));
    }catch{res.destroy();}
  });
  server.acceptHost=acceptHost;
  server.maxConnections=128;
  server.on("upgrade",(req,socket,head)=>{
    if(!sameOrigin(req,server.address().port,host)||!allows("WS",req.url))return socket.destroy();
    relay(req,socket,head,api);
  });
  return server;
}
if(process.argv[1]&&import.meta.url===pathToFileURL(process.argv[1]).href){
  const gateway=createGateway({api:Number(process.env.DE_API_PORT||5199),
    build:process.argv[2],host:process.env.DE_PUBLIC_HOST});
  // Keep all public hosts denied until the owner explicitly installs a tunnel hostname.
  if(process.env.DE_PUBLIC_HOST_FILE)process.on("SIGHUP",()=>{
    gateway.acceptHost("");
    try{
      gateway.acceptHost(readFileSync(process.env.DE_PUBLIC_HOST_FILE,"utf8").trim());
      console.log("Gateway host policy reloaded");
    }catch{console.warn("Only loopback is allowed");}
  });
  gateway.listen(Number(process.env.DE_GATEWAY_PORT||8174),"127.0.0.1",()=>console.log("Player gateway ready"));
}
