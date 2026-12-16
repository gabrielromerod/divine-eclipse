using System.Linq;
using DivineEclipse.Arena;
using UnityEditor;
using UnityEngine;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        public const string CatalogPath=EnvironmentRoot+"/DE_PracticeCatalog.asset";
        public const string PracticeUI="Assets/Scripts/Arena/UI/Practice.uxml";

        // Strong references keep art available in players, without Resources or an Editor lookup.
        public static PracticeCatalog PrepareCatalog()
        {
            var book=ScriptableObject.CreateInstance<PracticeCatalog>();
            book.settings=PracticeAsset();
            var abilities=Abilities();
            book.champions=book.settings.combat.roster.Select(c=>
            {
                var rows=abilities.Where(a=>a.god==c.id).OrderBy(a=>a.Index).ToArray();
                Require(rows.Length==4 && rows.All(a=>a.ability==c.actions[a.Index].name),c.id+" actions");
                return new ChampionArt
                {
                    id=c.id,prefab=Load<GameObject>(Prefab(c.id)),
                    portrait=Load<Texture2D>($"{Root}/UI/Portraits/DE_{c.id}_Portrait.png"),
                    effects=rows.Select(a=>Load<GameObject>(a.Asset)).ToArray(),
                    traceLengths=rows.Select(a=>a.Distance).ToArray(),
                    icons=rows.Select(a=>Load<Texture2D>(a.Icon)).ToArray()
                };
            }).ToArray();
            book.creatures=Wildlife().Select(g=>new GuardArt{id=g.id,prefab=Load<GameObject>(g.PrefabFile)}).ToArray();
            book.arc=Save(new Material(Load<Shader>("Assets/Scripts/Visuals/DE_Marks.shader")){name="DE_Eclipse_Marks"},
                EnvironmentRoot+"/Materials/DE_Eclipse_Marks.mat");
            var echo=Load<Shader>("Assets/Scripts/Visuals/DE_Silhouette.shader");
            Require(!ShaderUtil.ShaderHasError(echo),"player silhouette shader");
            book.silhouette=Save(new Material(echo){name="DE_Eclipse_Silhouette"},EnvironmentRoot+"/Materials/DE_Eclipse_Silhouette.mat");
            book=Save(book,CatalogPath);
            AssetDatabase.SaveAssets();
            return book;
        }
    }
}
