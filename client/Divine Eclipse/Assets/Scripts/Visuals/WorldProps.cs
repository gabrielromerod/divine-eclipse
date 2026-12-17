using System.Collections.Generic;
using DivineEclipse.Arena;
using UnityEngine;

namespace DivineEclipse.Visuals
{
    // Draws the match objectives in the 3D world: spinning gold for loot, glowing rings for
    // sanctuaries and altars, and tall beams for the relics. It only mirrors Session.Markers.
    internal sealed class WorldProps
    {
        sealed class Prop { public MarkerKind kind; public GameObject root; public Transform spin; public bool tilt; }

        static readonly Color Cyan = new Color32(70, 210, 255, 255), Pink = new Color32(255, 140, 200, 255);
        static readonly Color Gold = new Color32(255, 214, 64, 255), Green = new Color32(110, 240, 150, 255),
            Purple = new Color32(190, 120, 255, 255), Orange = new Color32(255, 160, 60, 255), Red = new Color32(255, 80, 80, 255);

        readonly Transform parent;
        readonly List<Prop> props = new List<Prop>();
        static Material flat;

        public WorldProps(Transform stage) { parent = new GameObject("World props").transform; parent.SetParent(stage, false); }

        public void Sync(PracticeSession game, float time)
        {
            var marks = game.Markers;
            for (int i = 0; i < marks.Count; i++)
            {
                if (i >= props.Count) props.Add(null);
                if (props[i] == null || props[i].kind != marks[i].kind) { if (props[i] != null) Object.Destroy(props[i].root); props[i] = Build(marks[i]); }
                var prop = props[i];
                prop.root.SetActive(true);
                ArenaFooting.At(marks[i].at, out var ground);
                prop.root.transform.position = ground;
                if (prop.spin != null)
                {
                    prop.spin.localRotation = prop.tilt ? Quaternion.Euler(0, time * 90f, 0) : Quaternion.Euler(90, time * 140f, 0);
                    prop.spin.localPosition = new Vector3(0, 1.1f + Mathf.Sin(time * 3f) * .15f, 0);
                }
            }
            for (int i = marks.Count; i < props.Count; i++) if (props[i] != null) props[i].root.SetActive(false);
        }

        Prop Build(Marker m)
        {
            var prop = new Prop { kind = m.kind, root = new GameObject("Prop " + m.kind) };
            prop.root.transform.SetParent(parent, false);
            switch (m.kind)
            {
                case MarkerKind.Loot:
                    var coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    Strip(coin); coin.transform.SetParent(prop.root.transform, false);
                    coin.transform.localScale = new Vector3(.9f, .08f, .9f);
                    coin.GetComponent<Renderer>().sharedMaterial = Solid(Gold);
                    prop.spin = coin.transform;
                    Line(prop.root.transform, Gold, 0, 3.2f, .1f, 2);
                    break;
                case MarkerKind.Cache:
                    var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    Strip(box); box.transform.SetParent(prop.root.transform, false);
                    box.transform.localScale = new Vector3(.9f, .9f, .9f);
                    box.GetComponent<Renderer>().sharedMaterial = Solid(Gold);
                    prop.spin = box.transform; prop.tilt = true;
                    Line(prop.root.transform, Gold, 0, 6f, .25f, 2);
                    break;
                case MarkerKind.Shop:
                    Ring(prop.root.transform, Pink, Mathf.Max(m.radius, 3f));
                    Line(prop.root.transform, Pink, 0, 5f, .25f, 2);
                    break;
                case MarkerKind.Sanctuary: Ring(prop.root.transform, Green, m.radius); break;
                case MarkerKind.Altar:
                    Ring(prop.root.transform, Purple, m.radius);
                    Line(prop.root.transform, Purple, 0, 4f, .2f, 2);
                    break;
                case MarkerKind.LostRelic: Line(prop.root.transform, Orange, 0, 7f, .35f, 2); break;
                case MarkerKind.Relic:
                    Ring(prop.root.transform, Red, Mathf.Max(m.radius, 4.7f));
                    Line(prop.root.transform, Red, 0, 14f, .7f, 2);
                    break;
            }
            return prop;
        }

        static void Strip(GameObject o) { var c = o.GetComponent<Collider>(); if (c) Object.Destroy(c); }

        static Material Solid(Color c)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Sprites/Default"));
            m.color = c; return m;
        }

        static Material Flat()
        {
            if (flat == null) flat = new Material(Shader.Find("Sprites/Default"));
            return flat;
        }

        static LineRenderer Line(Transform root, Color c, float from, float to, float width, int points)
        {
            var go = new GameObject("Beam"); go.transform.SetParent(root, false);
            var l = go.AddComponent<LineRenderer>();
            l.sharedMaterial = Flat(); l.useWorldSpace = false; l.positionCount = points;
            l.SetPosition(0, Vector3.up * (from + .05f)); l.SetPosition(1, Vector3.up * to);
            l.startWidth = width; l.endWidth = width * .25f;
            l.startColor = c; l.endColor = new Color(c.r, c.g, c.b, .05f);
            l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return l;
        }

        public static LineRenderer Ring(Transform root, Color c, float radius, float height = .25f, float width = .22f)
        {
            var go = new GameObject("Ring"); go.transform.SetParent(root, false);
            var l = go.AddComponent<LineRenderer>();
            const int n = 48;
            l.sharedMaterial = Flat(); l.useWorldSpace = false; l.loop = true; l.positionCount = n;
            for (int i = 0; i < n; i++)
            {
                float a = i * Mathf.PI * 2 / n;
                l.SetPosition(i, new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, 0));
            }
            l.startWidth = l.endWidth = width; l.startColor = l.endColor = c;
            // Drawn in its local XY plane, then laid flat so the ribbon faces the sky.
            l.alignment = LineAlignment.TransformZ;
            l.transform.localRotation = Quaternion.Euler(90, 0, 0);
            l.transform.localPosition = Vector3.up * height;
            l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return l;
        }
    }
}
