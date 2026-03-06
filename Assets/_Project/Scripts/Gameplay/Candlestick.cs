using UnityEngine;
using Project.Core;

namespace Project.Gameplay
{
    public class Candlestick : MonoBehaviour, IInteractable
    {
        [Header("Ustawienia")]
        [Tooltip("Ile 'realnych' świec reprezentuje ten obiekt")]
        [SerializeField] private int _candleCount = 4;
        
        [Tooltip("Zaznacz/Odznacz tutaj, aby ustawić stan początkowy świecy")]
        [SerializeField] private bool _isLit = false;

        [Header("Efekty Wizualne")]
        [SerializeField] private GameObject[] _flameEffects; 
        [SerializeField] private Light[] _lightSources;

        public bool IsLit => _isLit;
        
        // Zwraca liczbę płomieni dla managera (0 jeśli zgaszone)
        public int CurrentLitAmount => _isLit ? _candleCount : 0; 

        private void Awake()
        {
            // Synchronizujemy wizualia ze stanem bool na starcie
            UpdateVisuals();
        }

        public void Interact()
        {
            _isLit = !_isLit;
            UpdateVisuals();
            
            Debug.Log($"[Candlestick] {gameObject.name} (Wartość: {_candleCount}) jest teraz: {(_isLit ? "Zapalona" : "Zgaszona")}");
        }

        private void UpdateVisuals()
        {
            foreach (var flame in _flameEffects)
            {
                if (flame != null) flame.SetActive(_isLit);
            }

            foreach (var light in _lightSources)
            {
                if (light != null) light.enabled = _isLit;
            }
        }
    }
}