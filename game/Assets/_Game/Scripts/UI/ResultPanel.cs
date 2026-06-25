using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OneStrokeDemon
{
    public sealed class ResultPanel : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private TMP_Text ratingLabel;
        [SerializeField] private TMP_Text summaryLabel;
        [SerializeField] private TMP_Text reasonLabel;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button menuButton;

        private bool listenersRegistered;
        private bool visibleRequested;

        public event Action RestartRequested;
        public event Action MenuRequested;

        public bool IsVisible => panelRoot != null ? panelRoot.activeSelf : gameObject.activeSelf;
        public bool LastWasVictory { get; private set; }
        public string LastRating { get; private set; } = "C";
        public string LastReason { get; private set; } = string.Empty;

        public void Configure(
            GameObject root,
            TMP_Text title,
            TMP_Text rating,
            TMP_Text summary,
            TMP_Text reason,
            Button restart,
            Button menu)
        {
            panelRoot = root;
            titleLabel = title;
            ratingLabel = rating;
            summaryLabel = summary;
            reasonLabel = reason;
            restartButton = restart;
            menuButton = menu;
            RegisterListeners();
        }

        public void Show(
            bool victory,
            int shrineHealth,
            int shrineMaxHealth,
            float averageCinnabarRatio,
            int maxEdictTargets,
            float elapsedSeconds,
            string reason)
        {
            LastWasVictory = victory;
            LastReason = string.IsNullOrEmpty(reason) ? (victory ? "Boss sealed." : "Shrine fell.") : reason;
            LastRating = CalculateRating(victory, shrineHealth, shrineMaxHealth, elapsedSeconds);

            if (titleLabel != null)
            {
                titleLabel.text = victory ? "Victory" : "Defeat";
            }

            if (ratingLabel != null)
            {
                ratingLabel.text = $"Rating {LastRating}";
            }

            if (summaryLabel != null)
            {
                summaryLabel.text =
                    $"Shrine {Mathf.Max(0, shrineHealth)}/{Mathf.Max(1, shrineMaxHealth)}\n" +
                    $"Average Cinnabar {Mathf.Clamp01(averageCinnabarRatio):P0}\n" +
                    $"Max Edict Targets {Mathf.Max(0, maxEdictTargets)}\n" +
                    $"Time {Mathf.Max(0f, elapsedSeconds):0}s";
            }

            if (reasonLabel != null)
            {
                reasonLabel.text = LastReason;
            }

            visibleRequested = true;
            SetVisible(true);
        }

        public void Hide()
        {
            visibleRequested = false;
            SetVisible(false);
        }

        private void Awake()
        {
            if (panelRoot == null)
            {
                panelRoot = gameObject;
            }

            RegisterListeners();
            if (!visibleRequested)
            {
                Hide();
            }
        }

        private void OnDestroy()
        {
            UnregisterListeners();
        }

        private void RegisterListeners()
        {
            if (listenersRegistered)
            {
                return;
            }

            if (restartButton != null)
            {
                restartButton.onClick.AddListener(HandleRestartClicked);
            }

            if (menuButton != null)
            {
                menuButton.onClick.AddListener(HandleMenuClicked);
            }

            listenersRegistered = true;
        }

        private void UnregisterListeners()
        {
            if (!listenersRegistered)
            {
                return;
            }

            if (restartButton != null)
            {
                restartButton.onClick.RemoveListener(HandleRestartClicked);
            }

            if (menuButton != null)
            {
                menuButton.onClick.RemoveListener(HandleMenuClicked);
            }

            listenersRegistered = false;
        }

        private void HandleRestartClicked()
        {
            RestartRequested?.Invoke();
        }

        private void HandleMenuClicked()
        {
            MenuRequested?.Invoke();
        }

        private void SetVisible(bool visible)
        {
            var root = panelRoot != null ? panelRoot : gameObject;
            root.SetActive(visible);
        }

        private static string CalculateRating(bool victory, int shrineHealth, int shrineMaxHealth, float elapsedSeconds)
        {
            if (!victory)
            {
                return "C";
            }

            var ratio = shrineMaxHealth <= 0 ? 0f : shrineHealth / (float)shrineMaxHealth;
            if (ratio >= 0.8f && elapsedSeconds <= 480f)
            {
                return "S";
            }

            if (ratio >= 0.5f)
            {
                return "A";
            }

            return ratio > 0f ? "B" : "C";
        }
    }
}
