using System;
using UnityEngine;

namespace OneStrokeDemon
{
    // 镇妖印层数与简易图标表现，供符线叠印、神龛补攻和敕令引爆共用。
    public sealed class DemonMarkController : MonoBehaviour
    {
        private static Sprite generatedMarkSprite;

        [SerializeField] private int maxMarks = 5;
        [SerializeField] private SpriteRenderer markIcon;
        [SerializeField] private Vector3 iconLocalOffset = new Vector3(0f, 0.55f, 0f);
        [SerializeField] private float iconScale = 0.16f;
        [SerializeField] private Color lowMarkColor = new Color(1f, 0.85f, 0.2f, 0.9f);
        [SerializeField] private Color highMarkColor = new Color(1f, 0.15f, 0.05f, 1f);

        public event Action<int> MarksChanged;

        public int MarkCount { get; private set; }
        public int MaxMarks => Mathf.Max(1, maxMarks);
        public bool HasMarks => MarkCount > 0;

        public bool AddMark(int amount = 1)
        {
            if (amount <= 0)
            {
                return false;
            }

            return SetMarks(Mathf.Min(MaxMarks, MarkCount + amount));
        }

        public bool ClearMarks()
        {
            return SetMarks(0);
        }

        private bool SetMarks(int value)
        {
            // 所有层数变化都走同一入口，确保图标和监听事件保持同步。
            value = Mathf.Clamp(value, 0, MaxMarks);
            if (MarkCount == value)
            {
                return false;
            }

            MarkCount = value;
            UpdateIcon();
            MarksChanged?.Invoke(MarkCount);
            return true;
        }

        private void Awake()
        {
            EnsureIcon();
            UpdateIcon();
        }

        private void OnEnable()
        {
            UpdateIcon();
        }

        private void EnsureIcon()
        {
            // 没有正式美术时运行时生成占位图标，保证灰盒可读性和测试稳定。
            if (markIcon != null)
            {
                return;
            }

            var existing = transform.Find("MarkIcon");
            var iconObject = existing == null ? new GameObject("MarkIcon") : existing.gameObject;
            iconObject.transform.SetParent(transform, false);
            iconObject.transform.localPosition = iconLocalOffset;
            iconObject.transform.localScale = Vector3.one * iconScale;

            markIcon = iconObject.GetComponent<SpriteRenderer>();
            if (markIcon == null)
            {
                markIcon = iconObject.AddComponent<SpriteRenderer>();
            }

            markIcon.sprite = GetGeneratedMarkSprite();
            markIcon.sortingOrder = 30;
        }

        private void UpdateIcon()
        {
            EnsureIcon();
            markIcon.enabled = MarkCount > 0;
            if (MarkCount <= 0)
            {
                return;
            }

            var t = MaxMarks <= 1 ? 1f : (MarkCount - 1f) / (MaxMarks - 1f);
            markIcon.color = Color.Lerp(lowMarkColor, highMarkColor, t);
            markIcon.transform.localScale = Vector3.one * iconScale * (1f + MarkCount * 0.08f);
        }

        private static Sprite GetGeneratedMarkSprite()
        {
            // 生成一次隐藏 Sprite 并复用，避免每个敌人重复创建纹理资源。
            if (generatedMarkSprite != null)
            {
                return generatedMarkSprite;
            }

            var texture = new Texture2D(16, 16, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                hideFlags = HideFlags.HideAndDontSave
            };

            var pixels = new Color32[16 * 16];
            for (var y = 0; y < 16; y++)
            {
                for (var x = 0; x < 16; x++)
                {
                    var dx = Mathf.Abs(x - 7.5f);
                    var dy = Mathf.Abs(y - 7.5f);
                    var inside = dx + dy <= 7.5f;
                    pixels[y * 16 + x] = inside ? new Color32(255, 255, 255, 255) : new Color32(255, 255, 255, 0);
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            generatedMarkSprite = Sprite.Create(texture, new Rect(0f, 0f, 16f, 16f), new Vector2(0.5f, 0.5f), 16f);
            generatedMarkSprite.hideFlags = HideFlags.HideAndDontSave;
            return generatedMarkSprite;
        }
    }
}
