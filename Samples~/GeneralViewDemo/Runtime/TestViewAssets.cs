using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace general.view
{
    public class TestViewAssets : MonoBehaviour, IViewAssets
    {
        [Serializable]
        public class Entry
        {
            public string viewId;
            public GameObject prefab;
        }

        [SerializeField]
        private List<Entry> entries = new List<Entry>();

        [SerializeField]
        private bool createDefaultTemplates = true;

        private readonly Dictionary<string, GameObject> assets = new Dictionary<string, GameObject>();

        private void Awake()
        {
            Rebuild();
        }

        public void Rebuild()
        {
            assets.Clear();

            foreach (var entry in entries)
            {
                if (entry == null || string.IsNullOrEmpty(entry.viewId) || entry.prefab == null)
                    continue;

                assets[entry.viewId] = entry.prefab;
            }

            if (createDefaultTemplates)
            {
                EnsureTemplate<AView>(TestViewIds.A);
                EnsureTemplate<BView>(TestViewIds.B);
            }
        }

        public T GetAsset<T>(string name) where T : Object
        {
            if (TryGetAsset<T>(name, out var asset))
                return asset;

            return null;
        }

        public bool TryGetAsset<T>(string name, out T asset) where T : Object
        {
            asset = null;

            if (string.IsNullOrEmpty(name))
                return false;

            if (assets.TryGetValue(name, out var prefab) && prefab is T typedAsset)
            {
                asset = typedAsset;
                return true;
            }

            return false;
        }

        private void EnsureTemplate<TView>(ViewId viewId) where TView : ViewBase
        {
            var key = viewId.ToString();
            if (assets.ContainsKey(key))
                return;

            var existing = transform.Find(key);
            if (existing != null)
            {
                assets[key] = existing.gameObject;
                return;
            }

            var template = new GameObject(key);
            template.SetActive(false);
            template.AddComponent<TView>();
            template.transform.SetParent(transform, false);
            assets[key] = template;
        }
    }
}
