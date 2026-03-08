using UnityEngine;
using System.Collections;
using Project.Core; // Wymagane dla AudioManager

namespace Project.Gameplay
{
    public class SwordTurn : MonoBehaviour, IInteractable
    {
        [Header("Settings")]
        [SerializeField] private Transform _swordModel;
        [SerializeField] private float _rotationAngle = -53f;
        [SerializeField] private float _smoothTime = 0.3f;

        private int _clickCount = 0;
        private bool _isLocked = false;
        private bool _isAnimating = false;

        private void Awake()
        {
            if (_swordModel == null) 
            {
                _swordModel = transform;
                Debug.Log($"[SwordTurn] Automatyczne przypisanie modelu na: {gameObject.name}");
            }
        }

        public void Interact()
        {
            // Log 1: Próba wejścia w interakcję
            Debug.Log($"[SwordTurn] KLIKNIĘCIE! Stan -> Locked: {_isLocked}, Animating: {_isAnimating}");

            if (_isLocked) 
            {
                Debug.LogWarning("[SwordTurn] Interakcja odrzucona: Miecz jest ZABLOKOWANY (Lock).");
                return;
            }

            if (_isAnimating) 
            {
                Debug.LogWarning("[SwordTurn] Interakcja odrzucona: Animacja wciąż trwa.");
                return;
            }

            StartCoroutine(RotateSmoothly());
        }

        private IEnumerator RotateSmoothly()
        {
            _isAnimating = true;
            _clickCount++;

            // Log 2: Przygotowanie rotacji
            Quaternion startRotation = _swordModel.localRotation;
            Quaternion endRotation = startRotation * Quaternion.Euler(0, _rotationAngle, 0);
            
            Debug.Log($"[SwordTurn] START ANIMACJI nr {_clickCount}.");
            Debug.Log($"[SwordTurn] Kąty Euler (Start): {startRotation.eulerAngles} -> (Cel): {endRotation.eulerAngles}");

            float elapsed = 0;
            while (elapsed < _smoothTime)
            {
                _swordModel.localRotation = Quaternion.Slerp(startRotation, endRotation, elapsed / _smoothTime);
                elapsed += Time.deltaTime;
                yield return null;
            }

            // Log 3: Zakończenie
            _swordModel.localRotation = endRotation;
            _isAnimating = false;
            
            Debug.Log($"[SwordTurn] KONIEC ANIMACJI. Aktualny kąt Y: {_swordModel.localEulerAngles.y}");

            // DODANY DŹWIĘK: Wywoływany tylko przy 11. przekręceniu
            if (_clickCount == 11 && AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayRiddleSolved();
            }

            if (PuzzleManager.Instance != null)
            {
                Debug.Log($"[SwordTurn] Sprawdzanie zagadki w PuzzleManager (Kliknięcia: {_clickCount})");
                PuzzleManager.Instance.CheckPuzzle(_clickCount);
            }
            else
            {
                Debug.LogError("[SwordTurn] BŁĄD: Brak PuzzleManager.Instance na scenie!");
            }
        }

        public void Lock() 
        {
            _isLocked = true;
            Debug.Log("[SwordTurn] Miecz został zablokowany na stałe.");
        }
    }
}