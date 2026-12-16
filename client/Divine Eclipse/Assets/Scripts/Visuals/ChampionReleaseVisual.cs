using UnityEngine;

namespace DivineEclipse.Visuals
{
    // One caller per release key. Keeps each cast at the world pose of the event.
    // The local preview contains no targeting, cooldown, movement or hit logic.
    [DisallowMultipleComponent]
    public sealed class ChampionReleaseVisual : MonoBehaviour
    {
        [SerializeField] GameObject[] effects;
        GameObject[] slots;
        ParticleSystem[][] emitters;

        public GameObject Effect(int slot) => effects[slot];
        public GameObject Instance(int slot) => slots?[slot];
        public int ReleaseCount { get; private set; }
        public int LastSlot { get; private set; } = -1;

        public void Release(int slot)
        {
            if (effects == null || slot < 0 || slot >= effects.Length || effects[slot] == null) return;
            slots ??= new GameObject[effects.Length];
            emitters ??= new ParticleSystem[effects.Length][];
            if (!slots[slot])
            {
                slots[slot] = Instantiate(effects[slot], transform.position, transform.rotation);
                emitters[slot] = slots[slot].GetComponentsInChildren<ParticleSystem>();
            }
            slots[slot].transform.SetPositionAndRotation(transform.position, transform.rotation);
            foreach (var system in emitters[slot])
            {
                system.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
                system.Play(false);
            }
            LastSlot = slot;
            ReleaseCount++;
        }

        void OnDestroy()
        {
            if (slots == null) return;
            foreach (var instance in slots)
            {
                if (!instance) continue;
                if (Application.isPlaying) Destroy(instance);
                else DestroyImmediate(instance);
            }
        }
    }
}
