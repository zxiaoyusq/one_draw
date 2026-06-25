using TMPro;
using UnityEngine;

namespace OneStrokeDemon
{
    public sealed class BattleBootstrap : MonoBehaviour
    {
        [SerializeField] private TMP_Text stateLabel;

        public BattleStateMachine StateMachine { get; } = new BattleStateMachine();

        private void Awake()
        {
            StateMachine.StateChanged += OnStateChanged;
        }

        private void Start()
        {
            StateMachine.TryEnter(BattleState.WavePreview);
        }

        private void OnDestroy()
        {
            StateMachine.StateChanged -= OnStateChanged;
        }

        private void OnStateChanged(BattleState previous, BattleState current)
        {
            if (stateLabel != null)
            {
                stateLabel.text = current.ToString();
            }

            Debug.Log($"Battle state changed: {previous} -> {current}");
        }
    }
}
