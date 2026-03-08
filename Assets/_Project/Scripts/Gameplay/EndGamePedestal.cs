using UnityEngine;
using Project.UI;
using Project.Core;
using UnityEngine.SceneManagement;
using System.Collections;

namespace Project.Gameplay
{
    public class EndGamePedestal : MonoBehaviour, IInteractable
    {
        [Header("Typ Pedestału")]
        [SerializeField] private bool _isVictoryPedestal = false;

        [Header("Referencje UI (z Canvasu)")]
        [SerializeField] private GameObject _victoryPanel; // Przeciągnij tutaj panel z gratulacjami
        [SerializeField] private GameObject _defeatPanel;  // Przeciągnij tutaj panel Game Over

        private bool _isActivated = false;

        public void Interact()
        {
            if (_isActivated) return;
            _isActivated = true;

            if (_isVictoryPedestal)
            {
                // Odpalamy dźwięk zwycięstwa

                StartCoroutine(EndSequence(_victoryPanel));
            }
            else
            {
                // Odpalamy dźwięk porażki

                StartCoroutine(EndSequence(_defeatPanel));
            }
        }

        private IEnumerator EndSequence(GameObject panelToShow)
        {
            // 1. Czyścimy napisy zagadek, żeby nie zasłaniały finału
            if (RiddleManager.Instance != null) RiddleManager.Instance.ClearPersistentRiddle();

            // 2. Pokazujemy gotowy panel z Canvasu
            if (panelToShow != null) panelToShow.SetActive(true);

            // 3. Zatrzymujemy czas gry, żeby nic w tle się nie działo
            Time.timeScale = 0f;

            // 4. Czekamy 10 sekund czasu rzeczywistego
            yield return new WaitForSecondsRealtime(10f);

            // 5. Powrót do menu głównego (reload sceny)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}