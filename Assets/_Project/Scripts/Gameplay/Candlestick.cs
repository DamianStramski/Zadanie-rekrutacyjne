using UnityEngine;
using Project.Core;

namespace Project.Gameplay
{
    public class Candlestick : MonoBehaviour, IInteractable
    {
        [Header("Visuals")]
        [SerializeField] private GameObject[] _flameEffects; // Tablica dla 4 płomieni
        [SerializeField] private Light[] _lightSources;      // Tablica dla świateł

        private bool _isLit = false;
        public bool IsLit => _isLit;

        private void Awake()
        {
            UpdateVisuals();
        }

        public void Interact()
        {
            _isLit = !_isLit;
            UpdateVisuals();
            
            Debug.Log($"[Candlestick] Grupa świec jest teraz: {(_isLit ? "Zapalona" : "Zgaszona")}");
        }

        private void UpdateVisuals()
        {
            // Pętla przechodząca przez wszystkie płomienie
            foreach (var flame in _flameEffects)
            {
                if (flame != null) flame.SetActive(_isLit);
            }

            // Pętla przechodząca przez wszystkie światła
            foreach (var light in _lightSources)
            {
                if (light != null) light.enabled = _isLit;
            }
        }
    }
}