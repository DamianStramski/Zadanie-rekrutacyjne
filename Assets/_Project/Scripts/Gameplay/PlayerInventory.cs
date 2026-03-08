using UnityEngine;

namespace Project.Gameplay
{
    public class PlayerInventory : MonoBehaviour
    {
        public static PlayerInventory Instance { get; private set; }

        [SerializeField] private int _maxPiles = 5; // Łącznie 5 stosów do znalezienia
        private int _currentPiles = 0;

        private void Awake() => Instance = this;

        public bool CanPickUp() => _currentPiles < _maxPiles;

        public int AddPile()
        {
            _currentPiles++;
            Debug.Log($"[Inventory] Zebrałeś stos czaszek. Masz: {_currentPiles}/{_maxPiles}");
            return _currentPiles;
        }

        public int GetPileCount() => _currentPiles;
        public bool HasAllPiles() => _currentPiles >= _maxPiles;
    }
}