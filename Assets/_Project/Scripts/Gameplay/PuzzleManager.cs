using UnityEngine;
using Project.UI;

namespace Project.Gameplay
{
    public class PuzzleManager : MonoBehaviour
    {
        public static PuzzleManager Instance { get; private set; }

        [Header("Puzzle Components")]
        [SerializeField] private Candlestick[] _clueCandles;
        [SerializeField] private SwordTurn _sword;
        [SerializeField] private FirstDoorTrigger _door;

        private void Awake() => Instance = this;

        public bool AreCandlesReady()
        {
            int totalLitCandles = 0;
            foreach (var candle in _clueCandles)
            {
                if (candle != null)
                {
                    // Sumujemy realną liczbę płomieni (np. 4 + 4 + 3 = 11)
                    totalLitCandles += candle.CurrentLitAmount;
                }
            }
            
            Debug.Log($"[PuzzleManager] Razem zapalonych płomieni: {totalLitCandles}/11");
            return totalLitCandles == 11; 
        }

        public void CheckPuzzle(int clickCount)
        {
            // Warunek: zagadka rozwiązana po 11 kliknięciach miecza, gdy płonie 11 świec
            if (clickCount == 11 && AreCandlesReady())
            {
                Solve();
            }
        }

        private void Solve()
{
    Debug.Log("[PuzzleManager] ZAGADKA ROZWIĄZANA! Wywołuję Solve()");
    if (_sword != null) _sword.Lock();
    if (_door != null) _door.Open();
    
    RiddleManager.Instance.DisplayRiddle("Miecz wskazał drogę... \nKrwawa tajemnica pentagramu czeka.", false);
}
}
}