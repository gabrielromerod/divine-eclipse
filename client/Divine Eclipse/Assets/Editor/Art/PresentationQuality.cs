using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DivineEclipse.Visuals;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Pipeline=UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        static string PipelinePath(string name)=>"Assets/Settings/"+name+"_RPAsset.asset";
        static SerializedObject QualityMap()=>new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset").Single());

        // Keep the existing renderer GUIDs and quality indices. The desktop renderer
        // also serves as the fallback in Graphics Settings for the other scenes.
        public static string ConfigurePresets()
        {
            Require(!Application.isPlaying && !Lightmapping.isRunning,"Stop play and baking first");
            string[] tiers={"Mobile","Desktop","Web"};
            var settings=QualityMap();
            var entries=settings.FindProperty("m_QualitySettings");
            var platforms=settings.FindProperty("m_PerPlatformDefaultQuality");
            SerializedProperty Level(int i)=>entries.GetArrayElementAtIndex(i);
            string Name(int i)=>Level(i).FindPropertyRelative("name").stringValue;
            Require((entries.arraySize==2 || (entries.arraySize==3 && Name(2)=="Web")) &&
                Name(0)=="Mobile" && (Name(1)=="Desktop" || Name(1)=="PC"),"Unexpected quality map");
            if(!AssetDatabase.LoadAssetAtPath<Pipeline>(PipelinePath("Desktop")))
            {
                var error=AssetDatabase.MoveAsset(PipelinePath("PC"),PipelinePath("Desktop"));
                Require(string.IsNullOrEmpty(error),"Rename desktop pipeline "+error);
            }
            if(!AssetDatabase.LoadAssetAtPath<Pipeline>(PipelinePath("Web")))
                Require(AssetDatabase.CopyAsset(PipelinePath("Mobile"),PipelinePath("Web")),"Create Web pipeline");

            Undo.RegisterCompleteObjectUndo(settings.targetObject,"Divine Eclipse presentation presets");
            if(entries.arraySize==2)
            {
                // Duplicate Mobile without shifting the platform default indices.
                entries.InsertArrayElementAtIndex(0);
                entries.MoveArrayElement(0,2);
                Require(Name(2)=="Mobile","Clone the budget tier");
            }
            var targets=new List<string>();
            for(int i=0;i<platforms.arraySize;i++)
            {
                var pair=platforms.GetArrayElementAtIndex(i);
                string key=pair.FindPropertyRelative("first").stringValue;
                targets.Add(key);
                if(key=="WebGL")pair.FindPropertyRelative("second").intValue=2;
            }
            Require(targets.Contains("WebGL"),"No WebGL quality assignment");
            for(int i=0;i<tiers.Length;i++)
            {
                bool high=i==1;
                var pipeline=Load<Pipeline>(PipelinePath(tiers[i]));
                var asset=new SerializedObject(pipeline);
                Undo.RecordObject(pipeline,"Quality for "+tiers[i]);
                asset.FindProperty("m_MainLightShadowsSupported").boolValue=true;
                asset.FindProperty("m_MainLightShadowmapResolution").intValue=high?2048:1024;
                asset.FindProperty("m_ShadowDistance").floatValue=high?64f:42f;
                asset.FindProperty("m_ShadowCascadeCount").intValue=high?2:1;
                if(high)asset.FindProperty("m_Cascade2Split").floatValue=.465f;
                asset.FindProperty("m_SoftShadowsSupported").boolValue=high;
                asset.FindProperty("m_ShadowDepthBias").floatValue=high?.12f:.23f;
                asset.FindProperty("m_ShadowNormalBias").floatValue=.32f;
                asset.FindProperty("m_RenderScale").floatValue=high?1f:.8f;
                asset.ApplyModifiedProperties();
                AssetDatabase.SaveAssetIfDirty(pipeline);
                var level=Level(i);
                level.FindPropertyRelative("name").stringValue=tiers[i];
                level.FindPropertyRelative("customRenderPipeline").objectReferenceValue=pipeline;
                level.FindPropertyRelative("shadowmaskMode").intValue=(int)ShadowmaskMode.Shadowmask;
                level.FindPropertyRelative("skinWeights").intValue=(int)SkinWeights.TwoBones;
                level.FindPropertyRelative("shadowDistance").floatValue=pipeline.shadowDistance;
                level.FindPropertyRelative("shadowCascades").intValue=high?2:1;
                if(i==1)continue;
                var exclusions=level.FindPropertyRelative("excludedTargetPlatforms");
                var exclude=i==2?targets.Where(t=>t!="WebGL").ToArray():new[]{"Standalone","WebGL"};
                exclusions.arraySize=exclude.Length;
                for(int j=0;j<exclude.Length;j++)exclusions.GetArrayElementAtIndex(j).stringValue=exclude[j];
            }
            settings.ApplyModifiedProperties();
            // Changes to a project settings object need the project-wide save.
            EditorUtility.SetDirty(settings.targetObject);
            AssetDatabase.SaveAssets();
            return InspectPresets();
        }

        public static string InspectPresets()
        {
            var settings=QualityMap();
            var entries=settings.FindProperty("m_QualitySettings");
            var platforms=settings.FindProperty("m_PerPlatformDefaultQuality");
            var rows=new List<string>{"platform,tier,asset,renderScale,shadowSize,range,cascades,soft,weights,mask,rateHz"};
            var expected=new Dictionary<string,string>{{"iPhone","Mobile"},{"Android","Mobile"},{"WebGL","Web"},{"Standalone","Desktop"}};
            for(int i=0;i<platforms.arraySize;i++)
            {
                var pair=platforms.GetArrayElementAtIndex(i);
                string key=pair.FindPropertyRelative("first").stringValue;
                if(!expected.TryGetValue(key,out string tier))continue;
                var index=pair.FindPropertyRelative("second").intValue;
                var entry=entries.GetArrayElementAtIndex(index);
                var asset=(Pipeline)entry.FindPropertyRelative("customRenderPipeline").objectReferenceValue;
                var weights=entry.FindPropertyRelative("skinWeights").intValue;
                var mode=(ShadowmaskMode)entry.FindPropertyRelative("shadowmaskMode").intValue;
                bool high=tier=="Desktop";
                Require(entry.FindPropertyRelative("name").stringValue==tier && AssetDatabase.GetAssetPath(asset)==PipelinePath(tier)
                    && asset.shadowDistance==(high?64:42) && asset.mainLightShadowmapResolution==(high?2048:1024)
                    && asset.shadowCascadeCount==(high?2:1) && asset.supportsSoftShadows==high && weights==2
                    && asset.supportsMainLightShadows && mode==ShadowmaskMode.Shadowmask,"Quality mismatch "+key);
                var excluded=entry.FindPropertyRelative("excludedTargetPlatforms");
                for(int j=0;j<excluded.arraySize;j++)
                    Require(excluded.GetArrayElementAtIndex(j).stringValue!=key,"Excluded default "+key);
                int hz=Mathf.RoundToInt(1/MotionQuality.Step(high));
                rows.Add($"{key},{tier},{asset.name},{asset.renderScale},{asset.mainLightShadowmapResolution},{asset.shadowDistance},"+
                    $"{asset.shadowCascadeCount},{asset.supportsSoftShadows},{weights},{mode},{hz}");
            }
            Require(rows.Count==5,"Missing quality tier");
            File.WriteAllLines(Output("art/evidence/Presentation/Presets.csv"),rows);
            return string.Join(" / ",rows.Skip(1));
        }
    }
}
