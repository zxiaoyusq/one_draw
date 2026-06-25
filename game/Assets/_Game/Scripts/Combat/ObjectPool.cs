using System.Collections.Generic;
using UnityEngine;

namespace OneStrokeDemon
{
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
