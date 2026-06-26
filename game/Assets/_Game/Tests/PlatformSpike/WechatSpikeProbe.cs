using UnityEngine;
using UnityEngine.UI;

namespace OneStrokeDemon.PlatformSpike
{
    // 微信小游戏 Spike 探针，只验证屏幕、按钮和音频基础能力，不承载游戏业务逻辑。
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
            // 启动时生成临时音频、刷新屏幕尺寸，并输出 Spike 证据日志。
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
            // 测试按钮只写日志并播放提示音，用于人工确认导出环境交互正常。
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
            // 若未配置音频资源，则生成一段短蜂鸣音避免引入额外素材依赖。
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
