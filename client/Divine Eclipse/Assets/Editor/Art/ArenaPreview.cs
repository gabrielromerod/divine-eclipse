using System;
using System.Linq;
using DivineEclipse.Visuals;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using static DivineEclipse.Art.ArtPipeline;

namespace DivineEclipse.Art
{
    // Use Play Mode so closing a preview can never serialize closed paths, a tinted ring or camera poses.
    public sealed partial class ArenaPreview : EditorWindow
    {
        static readonly float[] Radii={113,73,53,33,16,4};
        static readonly string[] Owners={"Unclaimed","Greek","Japanese","Inca","Egyptian"};
        static readonly string[] Positions=ArtPipeline.Compass.Append("Final relic").ToArray();
        public static readonly float[] Duration={1,20,15,20}; // The strike length is an art sample.
        Camera cam;
        EnvironmentalEventVisual[] events;
        CaptureAreaVisual[] dials;
        EclipseRingVisual boundary;
        int slot;
        int owner;
        int tier;
        float fill;
        float radius=113;
        Vector2 scroll;

        [MenuItem("Divine Eclipse/Art/Arena preview")]
        static void ShowPanel()
        {
            var w=GetWindow<ArenaPreview>("Arena preview");
            w.minSize=new Vector2(355,460);
            w.Show();
        }
        bool mobileReview;
        PracticeView view;
        bool Ready
        {
            get
            {
                if((!Application.isPlaying&&!mobileReview) || SceneManager.GetActiveScene().path!=ArenaPath)return false;
                if(!view)view=UnityEngine.Object.FindAnyObjectByType<PracticeView>();
                return !view||!view.Running;
            }
        }
        void ExposeArena()
        {
            if(view&&view.hud.Root!=null)view.hud.Root.visible=false;
        }
        void Attach()
        {
            Require(Ready,"open Arena_MVP and enter Play Mode");
            var s=SceneManager.GetActiveScene();
            cam=Camera.main;
            boundary=InScene<EclipseRingVisual>(s).Single();
            var sky=InScene<EnvironmentalEventVisual>(s);
            var faces=InScene<CaptureAreaVisual>(s);
            events=ArtPipeline.Compass.Select(r=>sky.Single(v=>v.name.StartsWith("DE_"+r+"_"))).ToArray();
            dials=ArtPipeline.Compass.Append("Eclipse").Select(r=>faces.Single(v=>v.name.StartsWith("DE_"+r+"_"))).ToArray();
        }

        void Look(Vector3 focus,float size=11.2f,float distance=29.56f,bool top=false)
        {
            var rotation=top?Quaternion.Euler(90,0,0):Iso;
            cam.orthographicSize=size;
            cam.transform.SetPositionAndRotation(focus-rotation*Vector3.forward*distance,rotation);
            ArtPipeline.Focus(cam,focus);
        }

        void Event(int index,int phase)
        {
            ExposeArena();
            var display=events[index];
            if(phase==0)display.Stop();
            else if(phase==1)display.ShowWarning(5);
            else display.Play(Duration[index]);
            var first=display.transform.Find("Warning").GetChild(0).position;
            Look(first+Vector3.up*(index==0?2.71f:1.17f),index==0?7.37f:6.76f);
        }

        void CaptureArea(int area,int swatch,float progress)
        {
            ExposeArena();
            slot=area;
            fill=progress;
            owner=swatch+1;
            var display=dials[slot];
            display.SetOwner(swatch);
            display.SetProgress(fill);
            Look(display.transform.position+Vector3.up*.55f,5.17f);
        }

        void Ring(float meters,int step,bool top=true)
        {
            ExposeArena();
            radius=meters;
            tier=step;
            boundary.SetDamageTier(step);
            boundary.SetRadius(meters);
            if(top)Look(Vector3.zero,Mathf.Max(meters*1.08f,64f),143,true);
            else
            {
                Vector3 dir=Quaternion.Euler(0,meters>60?-45:-23,0)*Vector3.forward;
                Look(meters>7?dir*meters:Vector3.zero);
            }
        }

        void ResetView()
        {
            if(!Ready || !cam || !boundary)return;
            foreach(var fx in events)fx.Stop();
            foreach(var item in dials)
            {
                item.SetOwner(-1);
                item.ResetProgress();
            }
            if(view&&view.hud.Root!=null)view.hud.Root.visible=true;
            fill=0;owner=0;
            boundary.Hide();
            Look(Vector3.zero);
        }
        void OnDisable()=>ResetView();

        void OnGUI()
        {
            if(!Ready)
            {
                EditorGUILayout.HelpBox("Open Arena_MVP in Play Mode and stay on champion selection. Leave an active practice session before previewing events.",MessageType.Info);
                return;
            }
            if(!cam || !boundary)Attach();
            scroll=EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.LabelField("Regional events",EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Time is external. Stop restores the region. Lightning uses a one-second visual sample.",MessageType.None);
            for(int i=0;i<4;i++)
            {
                EditorGUILayout.BeginHorizontal();
                GUILayout.Label(Phenomena[i],GUILayout.Width(86));
                if(GUILayout.Button("Warn 5 s"))Event(i,1);
                if(GUILayout.Button("Play "+Duration[i]+" s"))Event(i,2);
                if(GUILayout.Button("Stop"))Event(i,0);
                EditorGUILayout.EndHorizontal();
            }
            EditorGUILayout.Space(12);
            EditorGUILayout.LabelField("Eclipse boundary",EditorStyles.boldLabel);
            EditorGUILayout.BeginHorizontal();
            for(int j=0;j<Radii.Length;j++)
                if(GUILayout.Button(Radii[j]+" m"))Ring(Radii[j],j);
            EditorGUILayout.EndHorizontal();
            EditorGUI.BeginChangeCheck();
            radius=EditorGUILayout.Slider("Radius in meters",radius,4,113);
            tier=EditorGUILayout.IntSlider("Color tier",tier,0,5);
            if(EditorGUI.EndChangeCheck())Ring(radius,tier);
            EditorGUILayout.BeginHorizontal();
            if(GUILayout.Button("At the edge"))Ring(radius,tier,false);
            if(GUILayout.Button("Hide boundary"))boundary.Hide();
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.Space(12);
            EditorGUILayout.LabelField("Capture areas",EditorStyles.boldLabel);
            EditorGUI.BeginChangeCheck();
            slot=EditorGUILayout.Popup("Objective",slot,Positions);
            owner=EditorGUILayout.Popup("Swatch",owner,Owners);
            fill=EditorGUILayout.Slider("Progress",fill,0,1);
            if(EditorGUI.EndChangeCheck())CaptureArea(slot,owner-1,fill);
            EditorGUILayout.BeginHorizontal();
            if(GUILayout.Button("Focus"))CaptureArea(slot,owner-1,fill);
            if(GUILayout.Button("Reset fill")){fill=0;dials[slot].ResetProgress();}
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.Space(12);
            if(GUILayout.Button("Stop everything and restore camera"))ResetView();
            if(GUILayout.Button("Capture and verify every state"))Debug.Log(CaptureStates());
            EditorGUILayout.EndScrollView();
        }
    }
}
