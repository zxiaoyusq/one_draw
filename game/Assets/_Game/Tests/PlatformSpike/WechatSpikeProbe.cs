using UnityEngine;
using UnityEngine.UI;

namespace OneStrokeDemon.PlatformSpike
{
    public sealed class WechatSpikeProbe : MonoBehaviour
    {
        [SerializeField] private Text screenSizeText;
        [SerializeField] private Button testButton;
        [SerializeField] private AudioSource audioSource;

        private void Awake()
        {
            if (testButton != null)
            {
                testButton.onClick.AddListener(OnTestButtonClicked);
            }
        }

        private void Start()
        {
            EnsureAudioClip();
            UpdateScreenSizeText();
            Debug.Log($"TASK-020 spike scene started at {Screen.width}x{Screen.height}.");
        }

        private void OnDestroy()
        {
            if (testButton != null)
            {
                testButton.onClick.RemoveListener(OnTestButtonClicked);
            }
        }

        private void OnTestButtonClicked()
        {
            Debug.Log("TASK-020 spike button clicked.");
            if (audioSource != null)
            {
                audioSource.Play();
            }
        }

        private void UpdateScreenSizeText()
        {
            if (screenSizeText != null)
            {
                screenSizeText.text = $"Screen: {Screen.width} x {Screen.height}";
            }
        }

        private void EnsureAudioClip()
        {
            if (audioSource == null || audioSource.clip != null)
            {
                return;
            }

            const int sampleRate = 44100;
            const float durationSeconds = 0.18f;
            var sampleCount = Mathf.CeilToInt(sampleRate * durationSeconds);
            var samples = new float[sampleCount];

            for (var i = 0; i < samples.Length; i++)
            {
                var time = i / (float)sampleRate;
                samples[i] = Mathf.Sin(2f * Mathf.PI * 880f * time) * 0.18f;
            }

            var clip = AudioClip.Create("WechatSpikeBeep", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            audioSource.clip = clip;
        }
    }
}
