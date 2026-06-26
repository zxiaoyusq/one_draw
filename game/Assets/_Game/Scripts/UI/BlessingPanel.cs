using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OneStrokeDemon
{
    // 祝福选择面板，展示三选一祝福并把选择写入 BlessingRuntime。
    public sealed class BlessingPanel : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private Button[] optionButtons = new Button[3];
        [SerializeField] private TMP_Text[] optionLabels = new TMP_Text[3];

        private BlessingRuntime runtime;
        private bool listenersRegistered;

        public bool IsVisible => panelRoot != null ? panelRoot.activeSelf : gameObject.activeSelf;

        public void Show(BlessingRuntime blessingRuntime)
        {
            // 显示时刷新运行时引用和标签，确保选项对应当前局祝福数据。
            runtime = blessingRuntime;
            RegisterListeners();
            RefreshLabels();
            SetVisible(true);
        }

        public void Hide()
        {
            SetVisible(false);
        }

        public void Configure(GameObject root, TMP_Text title, Button[] buttons, TMP_Text[] labels)
        {
            panelRoot = root;
            titleLabel = title;
            optionButtons = buttons ?? new Button[3];
            optionLabels = labels ?? new TMP_Text[3];
            RefreshLabels();
        }

        private void Awake()
        {
            if (panelRoot == null)
            {
                panelRoot = gameObject;
            }

            RegisterListeners();
        }

        private void OnDestroy()
        {
            UnregisterListeners();
        }

        private void RegisterListeners()
        {
            // 按钮监听只注册一次，防止面板反复显示后重复触发。
            if (listenersRegistered || optionButtons == null)
            {
                return;
            }

            if (optionButtons.Length > 0 && optionButtons[0] != null)
            {
                optionButtons[0].onClick.AddListener(SelectFirst);
            }

            if (optionButtons.Length > 1 && optionButtons[1] != null)
            {
                optionButtons[1].onClick.AddListener(SelectSecond);
            }

            if (optionButtons.Length > 2 && optionButtons[2] != null)
            {
                optionButtons[2].onClick.AddListener(SelectThird);
            }

            listenersRegistered = true;
        }

        private void UnregisterListeners()
        {
            if (!listenersRegistered || optionButtons == null)
            {
                return;
            }

            if (optionButtons.Length > 0 && optionButtons[0] != null)
            {
                optionButtons[0].onClick.RemoveListener(SelectFirst);
            }

            if (optionButtons.Length > 1 && optionButtons[1] != null)
            {
                optionButtons[1].onClick.RemoveListener(SelectSecond);
            }

            if (optionButtons.Length > 2 && optionButtons[2] != null)
            {
                optionButtons[2].onClick.RemoveListener(SelectThird);
            }

            listenersRegistered = false;
        }

        private void RefreshLabels()
        {
            // 没有运行时配置时使用兜底文案，保证空场景测试也能显示。
            if (titleLabel != null)
            {
                titleLabel.text = "Choose Blessing";
            }

            if (optionLabels == null)
            {
                return;
            }

            for (var i = 0; i < optionLabels.Length; i++)
            {
                if (optionLabels[i] == null)
                {
                    continue;
                }

                var definition = runtime == null ? null : runtime.GetDefinition(i);
                optionLabels[i].text = definition == null
                    ? GetFallbackName(i)
                    : $"{definition.DisplayName}\n{definition.Description}";
            }
        }

        private void SelectFirst()
        {
            SelectIndex(0);
        }

        private void SelectSecond()
        {
            SelectIndex(1);
        }

        private void SelectThird()
        {
            SelectIndex(2);
        }

        private void SelectIndex(int index)
        {
            // 只有成功选中有效祝福后才关闭面板。
            if (runtime == null)
            {
                return;
            }

            var definition = runtime.GetDefinition(index);
            if (definition != null && runtime.SelectBlessing(definition.BlessingType))
            {
                Hide();
            }
        }

        private void SetVisible(bool visible)
        {
            var root = panelRoot != null ? panelRoot : gameObject;
            root.SetActive(visible);
        }

        private static string GetFallbackName(int index)
        {
            switch (index)
            {
                case 0:
                    return "Cinnabar Fierce";
                case 1:
                    return "Returning Edict";
                case 2:
                    return "Small Seal Art";
                default:
                    return "Blessing";
            }
        }
    }
}
