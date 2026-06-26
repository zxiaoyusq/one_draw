using UnityEngine;

namespace OneStrokeDemon
{
    [RequireComponent(typeof(RectTransform))]
    // 安全区适配器，把 UI 根节点锚点限制在设备安全区域内。
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        private RectTransform rectTransform;
        private Rect lastSafeArea;
        private Vector2Int lastScreenSize;

        private void Awake()
        {
            if (!TryGetComponent(out rectTransform))
            {
                return;
            }

            Apply();
        }

        private void Update()
        {
            // 屏幕旋转或安全区变化时重新应用锚点。
            var screenSize = new Vector2Int(Screen.width, Screen.height);
            if (lastSafeArea != Screen.safeArea || lastScreenSize != screenSize)
            {
                Apply();
            }
        }

        private void Apply()
        {
            // 将像素安全区转换成 Canvas 锚点坐标。
            lastSafeArea = Screen.safeArea;
            lastScreenSize = new Vector2Int(Screen.width, Screen.height);

            if (Screen.width <= 0 || Screen.height <= 0)
            {
                return;
            }

            if (rectTransform == null)
            {
                return;
            }

            var anchorMin = lastSafeArea.position;
            var anchorMax = lastSafeArea.position + lastSafeArea.size;
            anchorMin.x /= Screen.width;
            anchorMin.y /= Screen.height;
            anchorMax.x /= Screen.width;
            anchorMax.y /= Screen.height;

            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
        }
    }
}
