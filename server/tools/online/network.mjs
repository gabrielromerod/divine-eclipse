// Headless player. Only a client token and observed messages enter this object.
import {setTimeout as delay} from 'node:timers/promises';
import assert from 'node:assert/strict';

export async function until(action, description, seconds = 10) {
  const end = Date.now()+seconds*1000;
  while(Date.now()<end) {
    const result=await action();
    if(result) return result;
    await delay(100);
  }
  throw Error(description);
}

export class Player {
  #token;
  constructor(base,wallet,mode,level,allowedHost) {
    const u=new URL(base);
    const local=u.hostname==='127.0.0.1'&&u.protocol==='http:'&&base===u.origin;
    const assigned=mode==='simulated' && allowedHost && /^[a-z0-9-]+\.trycloudflare\.com$/.test(allowedHost)
      && base==='https://'+allowedHost;
    if(!local && !assigned)throw Error('Use loopback or the assigned simulated-only HTTPS host');
    this.base=base; this.wallet=wallet;this.mode=mode;this.level=level;
    this.requested=new Set();this.frames=0; this.errors=[]; this.events=new Map(); this.orders=0; this.joins=0; this.steps=0;
  }

  async api(path,body,method) {
    const headers={'Content-Type':'application/json'};
    if(this.#token)headers.Authorization='Bearer '+this.#token;
    const res=await fetch(this.base+path,{headers,method:method??(body?'POST':'GET'),redirect:'error',
      body:body?JSON.stringify(body):undefined,signal:AbortSignal.timeout(23000)});
    const obj=await res.json();
    if(!res.ok)throw Object.assign(Error(path+' '+res.status+' '+String(obj.code).slice(0,48)),
      {status:res.status,code:obj.code});
    return obj;
  }

  async login(sign) {
    const {wallet,mode}=this;
    const {challenge}=await this.api('/auth/challenge',{wallet,mode});
    assert.ok(challenge.startsWith('Sign in to Divine Eclipse: ') &&
      challenge.endsWith(mode==='solana'?' (Solana Devnet only)':' (simulated)'));
    const signature=await sign(challenge);
    const session=await this.api('/auth/verify',{wallet,mode,challenge,signature});
    this.#token=session.token;
  }

  async queue(stake=0) {
    const result=await this.api('/queue',{mode:this.mode,stake,difficulty:this.level});
    this.id=result.matchId;
  }
  async room() {
    this.id ||= await until(async()=> (await this.api('/me')).openMatchId,'No four-seat match',35);
    this.url='/matches/'+this.id;
    const room=await this.api(this.url);
    assert.equal(room.players.length,4); assert.equal(room.mode,this.mode);assert.equal(room.difficulty,this.level);
    this.me=room.players.findIndex(p=>p.wallet===this.wallet);
    return room;
  }
  post(row){if(this.ws?.readyState===1){this.ws.send(JSON.stringify(row));this.orders++;}}
  async resume(brain,options={}) {
    const ws=this.ws=new WebSocket(this.base.replace(/^http/,'ws')+'/ws/matches/'+this.id);
    let ready=false;
    ws.onopen=()=>this.post({...options,type:'Resume',token:this.#token,lastSeq:this.events.size});
    ws.onerror=()=>{this.failed=true;};
    ws.onmessage=e=>{
      if(ws!==this.ws)return;
      const msg=JSON.parse(e.data);
      if(msg.type==='Welcome'){
        ready=true;this.joins++;this.requested.clear();
        this.state=msg.match.state;this.alive=msg.match.players[this.me].alive;
      }
      if(msg.type==='PhaseChanged')this.state=msg.state;
      if(msg.type==='Error')this.errors.push(msg.replyTo+' '+msg.code);
      if(msg.type==='MatchEnded')this.result=msg.result;
      if(msg.type==='LedgerEvent')this.events.set(msg.seq,msg.eventId);
      if(this.alive && msg.contract?.state==='Active' && !msg.contract.accepted.includes(this.wallet)
        && (!msg.contract.recipient || msg.contract.recipient===this.wallet)&&!this.requested.has(msg.contract.id)){
        this.requested.add(msg.contract.id);
        this.post({type:'ContractAccept',contractId:msg.contract.id});
      }
      if(this.alive && msg.type==='CoopProposed' && msg.contract.proposal[this.wallet] && !msg.contract.agreed.includes(this.wallet))
        this.post({type:'CoopRespond',contractId:msg.contract.id,agree:true});
      if(msg.type==='Snapshot'){
        this.frames++;this.steps=msg.step;
        this.alive=msg.units[msg.you.unit]?.alive;
        if(this.alive)brain(this,msg);
      }
    };
    await until(()=>ready,'No Welcome');
  }
  async close() {
    if(!this.ws||this.ws.readyState===3)return;
    this.ws.close();
    await until(()=>this.ws.readyState===3,'Client did not close');
  }
  report() {
    return {seat:this.me,frames:this.frames,resumes:this.joins,steps:this.steps,orders:this.orders,errors:this.errors,
      observedLedgerEvents:this.events.size,...(this.travelStats?{movement:this.travelStats}:{})};
  }
}
