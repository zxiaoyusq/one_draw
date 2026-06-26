using UnityEngine;

namespace OneStrokeDemon
{
    // 灰盒命中反馈：短暂闪白，让符线、敕令和神龛补攻都有可见命中感。
    public sealed class DemonHitFeedback : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer[] renderers;
        [SerializeField] private Color hitColor = Color.white;
        [SerializeField] private float flashSeconds = 0.08f;

        private Color[] originalColors;
        private float remainingFlashSeconds;

        public void Play()
        {
            EnsureRenderers();
            if (renderers.Length == 0)
            {
                return;
            }

            remainingFlashSeconds = Mathf.Max(0.01f, flashSeconds);
            SetColors(hitColor);
        }

        private void Awake()
        {
            EnsureRenderers();
        }

        private void Update()
        {
            if (remainingFlashSeconds <= 0f)
            {
                return;
            }

            remainingFlashSeconds -= Time.deltaTime;
            if (remainingFlashSeconds <= 0f)
            {
                RestoreColors();
            }
        }

        private void EnsureRenderers()
        {
            // 自动收集子 SpriteRenderer，减少敌人 Prefab 手动绑定成本。
            if (renderers == null || renderers.Length == 0)
            {
                renderers = GetComponentsInChildren<SpriteRenderer>(true);
            }

            if (originalColors != null && originalColors.Length == renderers.Length)
            {
                return;
            }

            originalColors = new Color[renderers.Length];
            for (var i = 0; i < renderers.Length; i++)
            {
                originalColors[i] = renderers[i] == null ? Color.white : renderers[i].color;
            }
        }

        private void SetColors(Color color)
        {
            for (var i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                {
                    renderers[i].color = color;
                }
            }
        }

        private void RestoreColors()
        {
            for (var i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                {
                    renderers[i].color = originalColors[i];
                }
            }
        }
    }
}
