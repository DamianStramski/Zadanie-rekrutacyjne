using UnityEngine;
using Project.UI;

namespace Project.Gameplay
{
    public class FinalChamberTrigger : MonoBehaviour
    {
        [Header("Przejście 1 (Góra)")]
        [SerializeField] private GameObject _door1;
        [SerializeField] private GameObject _wallBehind1;

        [Header("Przejście 2 (Góra)")]
        [SerializeField] private GameObject _door2;
        [SerializeField] private GameObject _wallBehind2;

        [SerializeField] private PentagramTrigger _pentagram; // Przeciągnij tu obiekt z Pentagramem
        private bool _hasTriggered = false;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player") && !_hasTriggered)
            {
                // Sprawdzamy, czy ofiara została złożona
                if (_pentagram != null && _pentagram._isSacrificeDone)
                {
                    _hasTriggered = true;
                    UnlockChamber();
                }
            }
        }

        private void UnlockChamber()
        {
            // Znikamy przejścia dokładnie jak w Twoim FirstDoor
            if (_door1) _door1.SetActive(false);
            if (_wallBehind1) _wallBehind1.SetActive(false);

            if (_door2) _door2.SetActive(false);
            if (_wallBehind2) _wallBehind2.SetActive(false);

            // Wyświetlamy Zagadkę nr 4
            string riddle4 = "Dwie drogi przed Tobą, lecz jedna jest kłamstwem,\n" +
                             "Jedna Cię wywiezie, druga będzie sędzią i państwem.\n" +
                             "Wybierz piedestał, co światłem nie mami,\n" +
                             "By nie zostać tu na wieki z duchami.";
            
            RiddleManager.Instance.DisplayRiddle(riddle4, true);
            Debug.Log("[FinalChamber] Drogi odblokowane przez usunięcie ścian.");
        }
    }
}