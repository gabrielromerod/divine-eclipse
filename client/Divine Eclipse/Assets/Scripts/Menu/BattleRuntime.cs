using System;
using System.Linq;
using DivineEclipse.Experience;
using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;

namespace DivineEclipse.Menu
{
    public sealed partial class MenuController
    {
        int priorLoot;
        bool steering;
        partial void BindJourney()
        {
            App.Posted+=row=>{
                if(row.type=="forfeit"||row.type=="stake"||row.type=="ticket")return;
                if(!Has("event."+row.type))return;
                ScreenUI.Toast(T("hud.posted",T("event."+row.type),Usdc.Delta(row.amount)));
                Sound(row.type=="armorLost"?"Impact":"Chime",.55f);
            };
            ScreenUI.NextView=NextSpectator;
            ScreenUI.Watching=()=>{
                if(!ArenaView||!ArenaView.Running)return T("hud.wait");
                var focus=ArenaView.Session.Units[ArenaView.CameraUnit];
                return focus.Alive?TitleFor(focus):T("hud.wait");
            };
            ScreenUI.LeaveBattle=()=>_=App.Abandon();
        }
        void NextSpectator()
        {
            if(!App.Match.Eliminated||!ArenaView||!ArenaView.Running)return;
            var g=ArenaView.Session;
            for(int i=1;i<=g.Population;i++)
            {
                int candidate=(ArenaView.CameraUnit+i)%g.Population;
                if(g.Units[candidate].Alive){ArenaView.CameraUnit=candidate;return;}
            }
        }
        partial void OnRoute(Page page)
        {
            if(!ArenaView||!attached)return;
            ArenaView.ClearHeld();
            if(page!=Page.Match)return;
            var root=ArenaView.hud.Root;
            foreach(string name in new[]{"stick","hotbar","player","labels"})
                root.Q(name).style.display=App.Match.Eliminated?DisplayStyle.None:DisplayStyle.Flex;
            if(App.Match.Eliminated)NextSpectator();
        }
        partial void MatchFrame(float dt)
        {
            if(!ArenaView||!ArenaView.Running)return;
            var m=App.Match;
            if(App.Flow.Here!=Page.Match)return;
            if(m.Eliminated&&!ArenaView.Session.Units[ArenaView.CameraUnit].Alive)NextSpectator();
            var loot=m.World?.carrying??0;
            if(priorLoot>loot&&m.Eliminated)ScreenUI.Alert("hud.dropped");
            priorLoot=loot;
        }
        partial void MatchNotice(EventRow signal)
        {
            if(App.Flow.Here!=Page.Match)return;
            int local=App.Match.Snapshot?.you?.unit??0;
            if(signal.kind=="BountyAppeared")ScreenUI.Alert("hud.wave");
            else if(signal.kind=="LootPicked"&&signal.unit==local)ScreenUI.Alert("hud.pickup");
            else if(signal.kind=="RelicCaptured"&&signal.unit!=local)ScreenUI.Alert("hud.rivalRelic");
            else if(signal.kind=="ForgeInterrupted")ScreenUI.Alert("forge.interrupt");
        }
        partial void ClearBattle()
        {
            ScreenUI.FieldGame=null;priorLoot=0;steering=false;
        }
    }
}
