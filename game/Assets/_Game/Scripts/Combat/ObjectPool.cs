using System.Collections.Generic;
using UnityEngine;

namespace OneStrokeDemon
{
    // 轻量对象池，用于复用敌人、弹道和频繁生成的表现对象。
    public sealed class ObjectPool<T> where T : Component
    {
        private readonly T prefab;
        private readonly Transform parent;
        private readonly Stack<T> inactive = new Stack<T>();
        private readonly HashSet<T> inactiveSet = new HashSet<T>();

        public ObjectPool(T prefab, Transform parent = null)
        {
            this.prefab = prefab != null ? prefab : throw new System.ArgumentNullException(nameof(prefab));
            this.parent = parent;
        }

        public int CreatedCount { get; private set; }
        public int InactiveCount => inactive.Count;
        public int ActiveCount => CreatedCount - inactive.Count;

        public T Get()
        {
            T instance;
            if (inactive.Count > 0)
            {
                // 优先复用缓存实例，减少战斗热路径上的 Instantiate 开销。
                instance = inactive.Pop();
                inactiveSet.Remove(instance);
            }
            else
            {
                instance = Object.Instantiate(prefab, parent);
                CreatedCount++;
            }

            instance.gameObject.SetActive(true);
            return instance;
        }

        public void Release(T instance)
        {
            // inactiveSet 防止同一对象被重复归还导致池计数失真。
            if (instance == null || inactiveSet.Contains(instance))
            {
                return;
            }

            instance.gameObject.SetActive(false);
            if (parent != null)
            {
                instance.transform.SetParent(parent, false);
            }

            inactive.Push(instance);
            inactiveSet.Add(instance);
        }
    }
}
