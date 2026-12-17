using System;
using UnityEngine;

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
            // Never overwrite another tier's pipeline with a resource reference.
            // An unsupported saved choice falls back to the active platform preset.
            if(qualityIndex<0)quality=QualitySettings.names[QualitySettings.GetQualityLevel()];
            QualitySettings.vSyncCount=0;
            Application.targetFrameRate=fps==30?30:60;
        }
        [NonSerialized] public bool temporary;
        public void Save(){if(temporary)return;PlayerPrefs.SetString(Key,JsonUtility.ToJson(this));PlayerPrefs.Save();}
    }
}
