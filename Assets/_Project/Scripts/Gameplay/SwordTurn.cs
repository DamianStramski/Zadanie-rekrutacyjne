using UnityEngine;
using DG.Tweening; 
using Project.Core;

namespace Project.Gameplay
{
    public class SwordTurn : MonoBehaviour, IInteractable
    {
        [Header("Settings")]
        [SerializeField] private Transform _swordModel; // Przeciągnij tu model miecza
        [SerializeField] private float _rotationDuration = 0.5f;

        private int _currentStep = 0; // 0 = 0°, 1 = 90°, 2 = 180°, 3 = 270°
        private bool _canRotate = true;

        public void Interact()
        {
            if (!_canRotate) return;

            // Zwiększamy krok (po 3 wraca do 0)
            _currentStep = (_currentStep + 1) % 4;
            float targetY = _currentStep * 90f;

            // Animacja DOTween z efektem "odbicia" na końcu
            _swordModel.DOLocalRotate(new Vector3(0, targetY, 0), _rotationDuration)
                       .SetEase(Ease.OutBack)
                       .OnComplete(() => {
                           // Dopiero po skończonej animacji sprawdzamy zagadkę
                           PuzzleManager.Instance.CheckPuzzle(_currentStep);
                       });
            
             Debug.Log($"[SwordTurn] Miecz obrócony do kroku: {_currentStep} ({targetY} stopni)");
             
        }

        public void Lock() => _canRotate = false;
    }
}