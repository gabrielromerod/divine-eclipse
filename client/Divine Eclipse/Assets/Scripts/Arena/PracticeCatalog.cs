using System;
using UnityEngine;

namespace DivineEclipse.Arena
{
    [Serializable] public sealed class ChampionArt
    {
        public string id;
        public GameObject prefab;
        public Texture2D portrait;
        public Texture2D[] icons;
        public GameObject[] effects;
        public float[] traceLengths;
    }

    [Serializable] public sealed class GuardArt
    {
        public string id;
        public GameObject prefab;
    }

    public sealed class PracticeCatalog : ScriptableObject
    {
        public PracticeSettings settings;
        public ChampionArt[] champions;
        public GuardArt[] creatures;
        public Material arc,silhouette;
        public ChampionArt Champion(string id)=>Array.Find(champions,c=>c.id==id);
        public GameObject Creature(string id)=>Array.Find(creatures,c=>c.id==id).prefab;
    }
}
