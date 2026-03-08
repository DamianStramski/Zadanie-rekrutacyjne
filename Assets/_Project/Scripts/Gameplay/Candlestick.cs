using UnityEngine;
using Project.Core;
using Project.UI; // DODAJ TO, aby widzieć RiddleManager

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

        private void Awake()
        {
            UpdateVisuals();
        }

        public void Interact()
        {
            _isLit = !_isLit;
            UpdateVisuals();
            
            Debug.Log($"[Candlestick] {gameObject.name} jest teraz: {(_isLit ? "Zapalona" : "Zgaszona")}");

            // Po każdej zmianie sprawdzamy, czy to już koniec zagadki
            CheckAllCandles();
        }

        private void CheckAllCandles()
        {
            // Znajdujemy wszystkie świeczniki na scenie
            Candlestick[] allCandles = FindObjectsByType<Candlestick>(FindObjectsSortMode.None);
            
            foreach (var candle in allCandles)
            {
                // Jeśli choć jedna nie jest zapalona, przerywamy sprawdzanie
                if (!candle.IsLit) return;
            }

            // Jeśli kod doszedł tutaj, oznacza to, że WSZYSTKIE są zapalone!
            TriggerRiddle2();
        }

        private void TriggerRiddle2()
        {
            if (RiddleManager.Instance != null)
            {
                // Najpierw czyścimy stary tekst z rogu
                RiddleManager.Instance.ClearPersistentRiddle();

                // Wyświetlamy nową zagadkę (isRiddle = true, kolor czarny)
                string text = "Zobacz miecz poległego wojownika\nLeży samotnie, nikogo już nie dotyka\n" +
                              "Teraz spójrz ile zapaliłeś świec\nI przekręc go tyle razy, to otworzysz pierwszy wiec";
                
                RiddleManager.Instance.DisplayRiddle(text, true);
                
                Debug.Log("[Puzzle] Zagadka nr 1 ukończona! Wyświetlam zagadkę nr 2.");
            }
        }

        private void UpdateVisuals()
        {
            foreach (var flame in _flameEffects) if (flame != null) flame.SetActive(_isLit);
            foreach (var light in _lightSources) if (light != null) light.enabled = _isLit;
        }
    }
}