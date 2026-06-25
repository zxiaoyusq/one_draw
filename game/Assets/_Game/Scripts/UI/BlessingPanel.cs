using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OneStrokeDemon
{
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
