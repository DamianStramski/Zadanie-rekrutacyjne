using UnityEngine;
using Project.Core;
using Project.UI;

namespace Project.Gameplay
{
    public class Candlestick : MonoBehaviour, IInteractable
    {
        [Header("Ustawienia")]
        [SerializeField] private int _candleCount = 4;
        [SerializeField] private bool _isLit = false;

        [Header("Efekty Wizualne")]
        [SerializeField] private GameObject[] _flameEffects;
        [SerializeField] private Light[] _lightSources;

        public bool IsLit => _isLit;
        public int CurrentLitAmount => _isLit ? _candleCount : 0;
        private void Awake() => UpdateVisuals();

        public void Interact()
        {
            _isLit = !_isLit;
            UpdateVisuals();
            CheckAllCandles();
        }

        private void CheckAllCandles()
        {
            Candlestick[] allCandles = FindObjectsByType<Candlestick>(FindObjectsSortMode.None);
            foreach (var candle in allCandles)
            {
                if (!candle.IsLit) return;
            }
            TriggerRiddle2();
        }

        private void TriggerRiddle2()
        {
            if (RiddleManager.Instance != null)
            {
                RiddleManager.Instance.ClearPersistentRiddle();
                string text = "Zobacz miecz poległego wojownika\nLeży samotnie...\n" +
                              "Teraz spójrz ile zapaliłeś świec\nI przekręc go tyle razy...";
                RiddleManager.Instance.DisplayRiddle(text, true);
            }

            // DŹWIĘK 1: Po zapaleniu wszystkich świeczek
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayRiddleSolved();
            }
        }

        private void UpdateVisuals()
        {
            foreach (var flame in _flameEffects) if (flame != null) flame.SetActive(_isLit);
            foreach (var light in _lightSources) if (light != null) light.enabled = _isLit;
        }
    }
}