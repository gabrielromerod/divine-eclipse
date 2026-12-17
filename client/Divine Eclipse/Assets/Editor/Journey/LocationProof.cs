using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DivineEclipse.Tools
{
    public sealed partial class JourneyRecorder
    {
        // Rehearsals change only a temporary in-memory stage in the Editor.
        IEnumerator SelectLocations()
        {
            var wait=new WaitForEndOfFrame();
            UI.Projection=true;
            App.Boot(true).GetAwaiter().GetResult();
            yield return WaitFor(()=>host.CutReady&&UI.FilmTime>.4f,"Timeline");
            host.enabled=false;
            var film=host.Prologue;
            var setups=new (float x,float z,float angle)[][]{
                new (float,float,float)[]{(0,51,0),(-1,54,0),(0,47,17),(0,29,0)},
                new (float,float,float)[]{(-56.6f,15.8f,28),(-57,15.6f,0),(-55,14.5f,37),(-55.4f,13.2f,42),
                    (-56.8f,3.7f,-10),(-57,2.5f,-42),(-51,4,-37),(-47,1,-22),
                    (-57,8,0),(-62,12,28),(-39,7,0),(-35,14,0)},
                new (float,float,float)[]{(54,21,0),(53,19,11),(51,18,15),(50,21,-15),
                    (30,-5,0),(30,-6,10),(32,-6,0),(36,-6,11),
                    (53,-10,0),(51,-10,0),(49,-7,22),(49,-3,0),
                    (46,-13,8),(39,-22,15),(44,-23,0),(48,-22,-40)},
                new (float,float,float)[]{(9,-63,0),(7,-66,0),(8,-65,16),(11,-64,12),
                    (0,-64,0),(1,-63,-17),(0,-60,0),(-5,-61,0),
                    (0,-54,-12),(9,-54,0),(9,-50,0),(0,-49,0),
                    (-11,-60,15),(19,-58,0),(22,-55,0),(0,-43,0)}
            };
            for(int id=0;id<4;id++)
                for(int n=0;n<setups[id].Length;n++)
                {
                    var pos=setups[id][n];film.Rehearse(id,new Vector3(pos.x,0,pos.z),pos.angle);
                    for(int k=0;k<3;k++)
                    {
                        double at=10+10*id+(k==0?2.8:k==1?5.8:8.35);
                        UI.FilmTime=(float)at;film.Project(at);UI.Tick(.1f);
                        yield return wait;
                        Picture($"view-{id}-{n:D2}-{k}");
                    }
                }
            host.enabled=true;
        }
    }
}
