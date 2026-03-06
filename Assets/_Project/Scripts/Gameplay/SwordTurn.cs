using UnityEngine;
using DG.Tweening;
using Project.Core;
using Project.UI;

namespace Project.Gameplay
{
    public class SwordTurn : MonoBehaviour, IInteractable
    {
        [Header("Settings")]
        [SerializeField] private Transform _swordModel;
        [SerializeField] private float _rotationDuration = 0.4f;

        private bool _isLocked = false;
        private int _clickCount = 0;

        public void Interact()
        {
            if (_isLocked) return;

            // Blokada: Miecz ruszy się tylko, gdy wszystkie 11 świec płonie
            if (!PuzzleManager.Instance.AreCandlesReady())
            {
                RiddleManager.Instance.DisplayRiddle("Miecz ani drgnie... Wszystkie 11 płomieni musi rozproszyć mrok.");
                return;
            }

            _clickCount++;

            // Obrót w lewo o 53 stopnie (ujemna wartość w osi Y oznacza obrót w lewo)
            // Używamy LocalAxisAdd, aby obracać "o" 53 stopnie od obecnej pozycji
            _swordModel.DOLocalRotate(new Vector3(0, -53f, 0), _rotationDuration, RotateMode.LocalAxisAdd)
                       .SetEase(Ease.OutQuad)
                       .OnComplete(() => {
                           PuzzleManager.Instance.CheckPuzzle(_clickCount);
                       });

            Debug.Log($"[SwordTurn] Kliknięcie nr: {_clickCount}. Obrót o 53 stopnie w lewo.");
        }

        public void Lock() => _isLocked = true;
    }
}