using System;
using UnityEngine;
using static DivineEclipse.Arena.Words;

namespace DivineEclipse.Experience
{
    [Serializable] public sealed class Preferences
    {
        public string quality;
        public int fps=60;
        public float music=.45f,sfx=.65f,voice=1f;
        public bool subtitles=true,introSeen;
        public string remembered;
        const string Key="divine.journey.preferences";
        public static Preferences Read()
        {
            var settings=PlayerPrefs.HasKey(Key)?JsonUtility.FromJson<Preferences>(PlayerPrefs.GetString(Key)):new Preferences();
            if(string.IsNullOrEmpty(settings.quality))settings.quality=QualitySettings.names[QualitySettings.GetQualityLevel()];
            return settings;
        }
        public void Apply()
        {
            int qualityIndex=Array.IndexOf(QualitySettings.names,quality);
            if(qualityIndex>=0&&qualityIndex!=QualitySettings.GetQualityLevel())QualitySettings.SetQualityLevel(qualityIndex);
            // Standalone and WebGL can strip the other named quality levels.
            // Match the same URP asset that the existing art review applies.
            var config=Resources.Load<GameSettings>("Journey/GameSettings");
            if(config&&config.pipelines!=null)
            {
                var set=Array.Find(config.pipelines,item=>item&&item.name==quality+"_RPAsset");
                if(set&&QualitySettings.renderPipeline!=set)QualitySettings.renderPipeline=set;
            }
            QualitySettings.vSyncCount=0;
            Application.targetFrameRate=fps==30?30:60;
        }
        [NonSerialized] public bool temporary;
        public void Save(){if(temporary)return;PlayerPrefs.SetString(Key,JsonUtility.ToJson(this));PlayerPrefs.Save();}
    }
}
