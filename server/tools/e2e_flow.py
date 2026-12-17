import json, urllib.request, sys
B="http://localhost:5290"; OP="e2ekey"; ok=True
def call(m,p,body=None,tok=None,op=False):
    h={"Content-Type":"application/json"}
    if tok: h["Authorization"]="Bearer "+tok
    if op: h["X-Operator-Key"]=OP
    r=urllib.request.Request(B+p,data=None if body is None else json.dumps(body).encode(),method=m,headers=h)
    try:
        with urllib.request.urlopen(r,timeout=20) as x: return x.status,json.loads(x.read() or b"null")
    except urllib.error.HTTPError as e: return e.code,json.loads(e.read() or b"null")
def step(name,cond,info=""):
    global ok; ok&=bool(cond); print(("OK  " if cond else "FAIL"),name,info)
def login(w):
    _,c=call("POST","/auth/challenge",{"wallet":w})
    s,t=call("POST","/auth/verify",{"wallet":w,"challenge":c["challenge"],"signature":f"dev:{w}:{c['challenge']}"}); return t["token"]
s,cfg=call("GET","/config"); step("config",s==200 and cfg["ticket"]==2000000,cfg["walletMode"])
tok=login("alice"); step("login",bool(tok))
s,_=call("PUT","/me/profile",{"name":"Alice","country":"PE"},tok); step("nickname+country",s==200)
s,f=call("POST","/me/faucet",{},tok); step("faucet 20 USDC",s==200,str(f))
s,q=call("POST","/queue",{"stake":3000000,"fillBots":True},tok); step("queue with bots",s==200 and q.get("status")=="matched",str(q))
mid=q["matchId"]
s,m=call("GET","/matches/"+mid,tok=tok); step("match state Funding",m["state"]=="Funding",str([p["champion"] for p in m["players"]]))
s,c=call("GET",f"/matches/{mid}/champions",tok=tok); step("champions screen data",s==200 and len(c["champions"])==16 and c["open"],f"mine={c['mine']['champion']}")
free=[x for x in c["champions"] if not x["takenBy"] and not x["mine"]]
s,pk=call("POST",f"/matches/{mid}/pick",{"champion":free[0]["champion"]},tok); step("pick champion",s==200,free[0]["champion"])
s,a=call("GET",f"/matches/{mid}/armor",tok=tok); step("armor screen data",s==200 and len(a["pieces"])==3 and a["stake"]==3000000,f"{a['pantheon']} {[p['name'] for p in a['pieces']]}")
step("armor split sums to stake",sum(p["value"] for p in a["pieces"])==3000000)
step("equipment options: 3 slots x 4 tiers",len(a["slots"])==3 and all(len(s["options"])==4 for s in a["slots"]))
s,l2=call("POST",f"/matches/{mid}/loadout",{"pieces":[5000000,1000000,0]},tok); step("choose items 5/1/0",s==200 and l2["stake"]==6000000,str(l2["stake"]))
s,bad=call("POST",f"/matches/{mid}/loadout",{"pieces":[2000000,0,0]},tok); step("invalid tier refused",s==400,str(bad.get("code")))
s,i=call("POST",f"/matches/{mid}/payment-intent",{},tok); step("payment intent",s==200 and i["amount"]==8000000,str(i["amount"]))
s,pc=call("POST",f"/matches/{mid}/payment-confirm",{"signature":"sim:"+i["reference"]},tok); step("pay ticket+stake",s==200,str(pc))
s,m=call("GET","/matches/"+mid,tok=tok); step("bots paid, match left Funding",m["state"]!="Funding",m["state"])
s,_=call("POST","/operator/clock/advance",{"seconds":200},op=True); step("prep countdown",s==200)
s,m=call("GET","/matches/"+mid,tok=tok); step("combat started",m["state"] in("Combat","Playing","Active") or "omb" in m["state"],m["state"])
for p in m["players"]:
    if p["wallet"]!="alice":
        s,_=call("POST",f"/operator/matches/{mid}/eliminate",{"victim":p["wallet"],"eliminator":"alice"},op=True)
step("others eliminated (alice wins)",s==200)
s,fin=call("POST",f"/operator/matches/{mid}/finish",{},op=True); step("finish & settle",s==200,str(fin if s!=200 else ""))
s,r=call("GET",f"/matches/{mid}/result",tok=tok); step("result rows",s==200 and len(r["rows"])==4 and r["rows"][0]["wallet"]=="alice",f"{r['state']} payout={r['rows'][0]['payout']}")
step("pot closes at zero",sum(x["payout"] for x in r["rows"])+r["platformReserve"]==23000000, f"sum={sum(x['payout'] for x in r['rows'])} reserve={r['platformReserve']}")
s,st=call("GET","/me/stats",tok=tok); step("stats updated",st["matches"]==1 and st["wins"]==1,str({k:st[k] for k in('matches','wins','podiums','totalWon')}))
s,me=call("GET","/me",tok=tok); step("balance after win",s==200,str(me["balance"])); 
s,l=call("GET","/rankings/players"); step("player ranking",len(l)>=1)
s,p=call("GET","/rankings/pantheons"); step("pantheon ranking",sum(x["wins"] for x in p)>=1)
s,pl=call("GET","/catalog/plates"); step("shop plates",len(pl)==16)
print("\nALL OK" if ok else "\nSOMETHING FAILED"); sys.exit(0 if ok else 1)
