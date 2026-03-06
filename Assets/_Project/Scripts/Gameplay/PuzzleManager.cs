using UnityEngine;
using Project.UI;

namespace Project.Gameplay
{
    public class PuzzleManager : MonoBehaviour
    {
        public static PuzzleManager Instance { get; private set; }

        [Header("Puzzle Components")]
        [SerializeField] private Candlestick[] _clueCandles; // Lista 4 świeczników
        [SerializeField] private SwordTurn _sword;
        [SerializeField] private FirstDoor _door;

        private void Awake() => Instance = this;

        public void CheckPuzzle(int swordStep)
        {
            // 1. Liczymy ile świec jest obecnie zapalonych
            int litCount = 0;
            foreach (var candle in _clueCandles)
            {
                if (candle.IsLit) litCount++;
            }

            // 2. Logika: jeśli np. 2 świece są zapalone, miecz musi być w kroku 2 (180°)
            // Dodajemy litCount > 0, żeby zagadka nie rozwiązała się sama przy 0 świecach i 0 obrotach
            if (swordStep == litCount && litCount > 0)
            {
                Solve();
            }
        }

        private void Solve()
        {
            _sword.Lock();
            _door.Open(); // Wywołanie otwarcia przejścia
            
            // Wyświetlenie komunikatu przez RiddleManager
            RiddleManager.Instance.DisplayRiddle("Miecz wskazał drogę... Tajemnica pentagramu czeka.");
        }
    }
}