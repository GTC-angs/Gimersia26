// VFXManager.cs — Auto-load prefab VFX dari Resources/Prefab/Vfx/Prefab + object pool.
// Fitur: mapping nama prefab -> VfxKey, Play(key, pos), pool instance, auto-return saat particle selesai.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Gimersia.System
{
    public enum VfxKey
    {
        BubbleBlupBlup,
        ClingCling,
        DropSnap,
        DustNyapu,
        MovementDust,
        PlacementDust
    }

    public class VFXManager : MonoBehaviour
    {
        public static VFXManager Instance { get; private set; }

        [SerializeField] private int _poolPerKey = 6;
        [SerializeField] private float _fallbackLifetime = 1.5f;

        private readonly Dictionary<VfxKey, GameObject> _prefabs = new Dictionary<VfxKey, GameObject>();
        private readonly Dictionary<VfxKey, List<GameObject>> _pool = new Dictionary<VfxKey, List<GameObject>>();

        public int LoadedPrefabCount => _prefabs.Count;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(this); return; }
            Instance = this;
            LoadPrefabs();
        }

        private void LoadPrefabs()
        {
            GameObject[] all = Resources.LoadAll<GameObject>("Prefab/Vfx/Prefab");
            for (int i = 0; i < all.Length; i++)
            {
                VfxKey? key = Classify(all[i].name);
                if (!key.HasValue) continue;
                _prefabs[key.Value] = all[i];
                _pool[key.Value] = new List<GameObject>();
            }
        }

        private static VfxKey? Classify(string name)
        {
            string n = name.ToLowerInvariant();
            if (n.Contains("bubbleblupblup")) return VfxKey.BubbleBlupBlup;
            if (n.Contains("clingcling")) return VfxKey.ClingCling;
            if (n.Contains("dropsnap")) return VfxKey.DropSnap;
            if (n.Contains("dustnyapu")) return VfxKey.DustNyapu;
            if (n.Contains("movementdust")) return VfxKey.MovementDust;
            if (n.Contains("placementdust")) return VfxKey.PlacementDust;
            return null;
        }

        public GameObject Play(VfxKey key, Vector3 position, Quaternion rotation)
        {
            if (!_prefabs.TryGetValue(key, out GameObject prefab)) return null;

            GameObject instance = Get(key);
            instance.SetActive(true);
            instance.transform.SetPositionAndRotation(position, rotation);

            ParticleSystem[] systems = instance.GetComponentsInChildren<ParticleSystem>(true);
            float lifetime = 0f;
            for (int i = 0; i < systems.Length; i++)
            {
                systems[i].Clear(true);
                systems[i].Play(true);
                float mainLife = systems[i].main.duration + systems[i].main.startLifetime.constantMax;
                if (mainLife > lifetime) lifetime = mainLife;
            }

            StartCoroutine(ReturnAfter(key, instance, Mathf.Max(_fallbackLifetime, lifetime)));
            return instance;
        }

        public GameObject Play(VfxKey key, Vector3 position) => Play(key, position, Quaternion.identity);

        private GameObject Get(VfxKey key)
        {
            List<GameObject> list = _pool[key];
            for (int i = 0; i < list.Count; i++)
            {
                if (!list[i].activeSelf) return list[i];
            }

            GameObject go = Instantiate(_prefabs[key], transform);
            go.SetActive(false);
            if (list.Count < _poolPerKey) list.Add(go);
            return go;
        }

        private IEnumerator ReturnAfter(VfxKey key, GameObject instance, float seconds)
        {
            yield return new WaitForSeconds(seconds);
            // instance.SetActive(false);
        }
    }
}
