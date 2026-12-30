using System;
using System.Collections.Generic;
using Blast.Core;
using UnityEngine;
using UnityEngine.Pool;

namespace Blast.Game
{
    /// <summary>
    /// Creates the right view for an item and reuses released ones. Every turn replaces many cubes;
    /// without pooling each of them would cost an Instantiate, a Destroy and garbage.
    /// </summary>
    public sealed class ItemViewPool : MonoBehaviour
    {
        [Serializable]
        private sealed class Entry
        {
            public ItemKind kind;
            public ItemView prefab;
        }

        [SerializeField] private Entry[] entries;

        private readonly Dictionary<ItemKind, ObjectPool<ItemView>> _pools = new Dictionary<ItemKind, ObjectPool<ItemView>>();

        private void Awake()
        {
            foreach (Entry entry in entries)
            {
                ItemView prefab = entry.prefab;

                _pools.Add(entry.kind, new ObjectPool<ItemView>(
                    () => Instantiate(prefab, transform),
                    view => view.gameObject.SetActive(true),
                    view => view.gameObject.SetActive(false)));
            }
        }

        public ItemView Get(BoardItem item)
        {
            ItemView view = _pools[item.Kind].Get();
            view.Bind(item);
            return view;
        }

        public void Release(ItemView view) => _pools[view.Item.Kind].Release(view);
    }
}