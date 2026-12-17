using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Experience
{
    public sealed class JourneyAssets : ScriptableObject
    {
        public Font display,body,bold;
        public TextAsset[] licenses;
        public StyleSheet styles;
        public VisualTreeAsset shell;
        public Texture2D[] images;
        public Texture2D Image(string key)=>Array.Find(images,t=>t!=null&&t.name==key);
        public Texture2D Portrait(string god)=>Image("DE_"+god+"_Portrait");
        public static JourneyAssets Load()=>Resources.Load<JourneyAssets>("Journey/Art");
    }
}
