using UnityEngine;

namespace Project.Gameplay
{
    public class FirstDoorTrigger : MonoBehaviour
    {
        [Header("Elementy do usunięcia")]
        [SerializeField] private GameObject _wallBehind; // Przeciągnij tutaj ścianę, która ma zniknąć razem z drzwiami

        private bool _isOpen = false;

        public void Open()
        {
            if (_isOpen) return;
            _isOpen = true;

            // Dezaktywujemy obiekt, na którym jest ten skrypt (czyli drzwi)
            gameObject.SetActive(false);

            // Dezaktywujemy ścianę za drzwiami, jeśli została przypisana
            if (_wallBehind != null)
            {
                _wallBehind.SetActive(false);
            }

            Debug.Log("[FirstDoorTrigger] Drzwi i ściana zniknęły.");
        }
    }
}