// Pure offline harness. Reuse the expired two-signature Unity fixture. No keys or RPC.
import {readFileSync} from "node:fs";
import vm from "node:vm";
import {test} from "node:test";
import assert from "node:assert/strict";
import {webcrypto} from "node:crypto";
import {EventEmitter} from "node:events";

const read = path => readFileSync(new URL(path, import.meta.url), "utf8");
const assets = "../Divine Eclipse/Assets/";
const bridge = read(assets+"WebGLTemplates/Eclipse/phantom.js");
const library = read("../../server/tools/chain/node_modules/@solana/web3.js/lib/index.iife.min.js");
const fixture = read(assets+"Scripts/Experience/Tests/OnlineWalletTests.cs");
const wire = fixture.match(/const string Wire="([^"]+)"/)[1];
const key = fixture.match(/const string Player="([^"]+)"/)[1];
const sig = fixture.match(/FromBase64String\("([^"]+)"\).CopyTo\(signed/)[1];
const challenge = Buffer.from("Sign in to Divine Eclipse: "+"7".repeat(32)+" (Solana Devnet only)").toString("base64");

function setup(meta=false) {
    const env = vm.createContext({location:{protocol:"https:",hostname:"test.invalid"}, isSecureContext:true,
        crypto:webcrypto, TextEncoder, TextDecoder, atob, btoa, setTimeout, clearTimeout, URL});
    vm.runInContext("globalThis.top = globalThis.window = globalThis.self = globalThis", env);
    vm.runInContext(library, env, {filename:"web3.js"});
    const p = Object.assign(new EventEmitter(), {
        isPhantom:true, publicKey:new env.solanaWeb3.PublicKey(key), isConnected:false, calls:[],
        async connect(){this.calls.push("connect");this.isConnected=true;return {publicKey:this.publicKey};},
        async disconnect(){this.isConnected=false;},
        async signMessage(data, format){
            this.calls.push("challenge");assert.equal(format,"utf8");
            assert.equal(Buffer.from(data).toString("base64"),challenge);
            return {signature:new Uint8Array(64),publicKey:this.publicKey};
        },
        async signTransaction(transaction){
            this.calls.push("deposit");
            transaction.addSignature(this.publicKey,Buffer.from(sig,"base64"));
            return transaction;
        }
    });
    env.phantom = {solana:p};
    if(meta) {
        const events=new EventEmitter();
        env.addEventListener=events.on.bind(events);
        env.Event=Event;
        env.dispatchEvent=()=>events.emit("eip6963:announceProvider",{detail:{info:{rdns:"io.metamask"}}});
        env.phantom=null;
    }
    vm.runInContext(bridge, env, {filename:"phantom.js"});
    const ui=env.DivinePhantom;
    async function run(op, body="") {
        const id=ui.begin(op,op===0?"":key,body);
        await new Promise(resolve=>setImmediate(resolve));
        return JSON.parse(ui.read(id));
    }
    return {p,ui,env,run};
}

test("top-level secure origin and a Phantom provider are required",()=>{
    const {p,ui,env}=setup();
    assert(ui.available());
    p.isPhantom=false;assert(!ui.available());p.isPhantom=true;
    env.location.protocol="http:";assert(!ui.available());
    env.location.hostname="127.0.0.1";assert(ui.available());
    env.isSecureContext=false;assert(!ui.available());
    env.isSecureContext=true;env.top={};assert(!ui.available());
});
test("connect, challenge and two-party deposit return without broadcasting",async()=>{
    const {p,run,ui}=setup();
    assert.equal((await run(0)).value,key);
    assert.equal(ui.current(),key);
    assert((await run(1,challenge)).ok);
    const result=await run(2,wire);
    assert(result.ok);
    const expected=Buffer.from(wire,"base64");
    Buffer.from(sig,"base64").copy(expected,1);
    assert.equal(result.value,expected.toString("base64"));
    assert.deepEqual(p.calls,["connect","challenge","deposit"]);
    ui.close();assert.equal(ui.current(),"");
});
test("wrong challenge or corrupted countersignature never opens a signing prompt",async()=>{
    const {p,run}=setup();
    await run(0);
    assert(!(await run(1,btoa("unexpected"))).ok);
    const raw=Buffer.from(wire,"base64");raw[72]^=1;
    assert(!(await run(2,raw.toString("base64"))).ok);
    assert.deepEqual(p.calls,["connect"]);
});
test("a changed account invalidates the operation and its session",async()=>{
    const {p,run,ui}=setup();
    await run(0);
    p.signMessage=async()=>{p.emit("accountChanged",null);return {signature:new Uint8Array(64)};};
    assert(!(await run(1,challenge)).ok);
    assert.equal(ui.current(),"");assert(!(await run(2,wire)).ok);
});
test("a cancelled or concurrent approval cannot overwrite a new login",async()=>{
    const {ui,run}=setup();
    const stale=ui.begin(0,"","");
    assert.equal(ui.begin(0,"",""),0);
    ui.close();
    assert((await run(0)).ok);
    assert(!JSON.parse(ui.read(stale)).ok);
    assert.equal(ui.current(),key);
});
test("rejected transactions return no exception body or alternate signature",async()=>{
    const {p,run}=setup();
    await run(0);
    p.signTransaction=async()=>{throw Error("synthetic rejection text");};
    assert.deepEqual(await run(2,wire),{ok:false,value:""});
    p.signTransaction=async()=>({serialize:()=>new Uint8Array(457)});
    assert(!(await run(2,wire)).ok);
});

const devnet="solana:EtWTRABZaYq6iMfeYKouRu166VU2xqa1";
function metamask() {
    const state=setup(true), calls=[];
    const grant={accounts:[devnet+":"+key],methods:["signMessage","signTransaction"]};
    const sessionScopes={[devnet]:grant};
    let notify;
    const fake={
        async createSession({optionalScopes}) {
            assert.deepEqual(Object.keys(optionalScopes),[devnet]);
            assert.deepEqual([...optionalScopes[devnet].methods],["signMessage","signTransaction"]);
            return {sessionScopes};
        },
        async getSession(){return {sessionScopes};},
        onNotification(fn){notify=fn;return ()=>{notify=null;};},
        async invokeMethod({scope,request:{method,params}}) {
            assert.equal(scope,devnet);
            assert.equal(params.account.address,key);
            calls.push(method);
            if(method==="signMessage") {
                assert.equal(params.message,challenge);
                return {signedMessage:challenge,signature:"1".repeat(63)+"2"};
            }
            assert.equal(method,"signTransaction");
            assert.equal(params.transaction,wire);
            assert.equal(params.scope,devnet);
            const buf=Buffer.from(wire,"base64");
            Buffer.from(sig,"base64").copy(buf,1);
            return {signedTransaction:buf.toString("base64")};
        }
    };
    state.env.createEclipseMetaMaskClient=()=>fake;
    return {...state,fake,calls,grant,change(){notify({method:"wallet_sessionChanged",params:{sessionScopes:{}}});}};
}
test("MetaMask requests only Devnet, signs the challenge and returns the exact co-signed deposit",async()=>{
    const {ui,run,calls}=metamask();
    assert(ui.available());
    assert.equal((await run(0)).value,key);
    const msg=await run(1,challenge);
    assert.equal(msg.value,Buffer.concat([Buffer.alloc(63),Buffer.from([1])]).toString("base64"));
    assert((await run(2,wire)).ok);
    assert.deepEqual(calls,["signMessage","signTransaction"]);
    ui.close();assert.equal(ui.current(),"");
});
test("MetaMask refuses other networks, multi-account ambiguity and missing grants",async()=>{
    for(const change of [g=>g.accounts=["solana:other:"+key],g=>g.accounts.push(devnet+":"+key),g=>g.methods.pop()]){
        const {run,grant,ui}=metamask();
        change(grant);assert.equal((await run(0)).ok,false);assert.equal(ui.current(),"");
    }
});
test("a MetaMask permission change invalidates an in-flight signature",async()=>{
    const {run,fake,change,ui}=metamask();
    await run(0);
    const invoke=fake.invokeMethod;
    fake.invokeMethod=async args=>{change();return invoke(args);};
    assert.equal((await run(1,challenge)).ok,false);assert.equal(ui.current(),"");
});
test("MetaMask rejects changed messages, invalid signatures and unsigned tickets",async()=>{
    const {run,fake,calls}=metamask();
    await run(0);
    assert(!(await run(1,btoa("unexpected"))).ok);
    assert.deepEqual(calls,[]);
    fake.invokeMethod=async()=>({signedMessage:"other",signature:"1".repeat(64)});
    assert(!(await run(1,challenge)).ok);
    fake.invokeMethod=async()=>({signedMessage:challenge,signature:"1".repeat(63)});
    assert(!(await run(1,challenge)).ok);
    fake.invokeMethod=async()=>({signedTransaction:wire});
    assert(!(await run(2,wire)).ok);
});
test("a rejected MetaMask request never falls back to Phantom",async()=>{
    const {env,p,fake,run,ui}=metamask();
    env.phantom={solana:p};
    env.document={getElementById:()=>({
        querySelector:()=>({}),addEventListener(type,fn){this.finish=fn;},
        showModal(){this.returnValue="metamask";this.finish();}
    })};
    fake.createSession=async()=>{throw Error("user declined");};
    assert.deepEqual(await run(0),{ok:false,value:""});
    assert.equal(ui.current(),"");
    assert.deepEqual(p.calls,[]);
});
