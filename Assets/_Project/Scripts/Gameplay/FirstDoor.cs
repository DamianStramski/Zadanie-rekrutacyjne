using UnityEngine;
using DG.Tweening; 

namespace Project.Gameplay
{
    public class FirstDoor : MonoBehaviour
    {
        [Header("Ustawienia Ruchu")]
        [SerializeField] private Vector3 _moveOffset = new Vector3(0, 3.5f, 0); // Przesunięcie o 3.5m w górę
        [SerializeField] private float _openDuration = 2.5f;
        [SerializeField] private Ease _easeType = Ease.InOutQuad;

        [Header("Opcjonalne")]
        [SerializeField] private GameObject _blockingWall; 

        private bool _isOpen = false;

        public void Open()
        {
            if (_isOpen) return;
            _isOpen = true;

            // Wyłączamy ścianę, jeśli została przypisana
            if (_blockingWall != null) _blockingWall.SetActive(false);

            // Animacja otwierania
            transform.DOMove(transform.position + _moveOffset, _openDuration)
                     .SetEase(_easeType);
            
            Debug.Log($"[FirstDoor] Drzwi {gameObject.name} zostały otwarte!");
        }
    }
}