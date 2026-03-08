using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

namespace Project.Gameplay
{
    public class MapKillZone : MonoBehaviour
    {
        [Header("UI Reference")]
        [SerializeField] private GameObject _gameOverPanel; // Przeciągnij tu swój DefeatPanel/GameOverPanel

        private bool _isTriggered = false;

        private void OnTriggerEnter(Collider other)
        {
            // Sprawdzamy, czy to gracz wpadł w kolizję
            if (!_isTriggered && other.CompareTag("Player"))
            {
                _isTriggered = true;
                StartCoroutine(FallGameOverSequence());
            }
        }

        private IEnumerator FallGameOverSequence()
        {
            Debug.Log("[KillZone] Gracz wypadł poza mapę!");

            // 1. Pokazujemy panel przegranej
            if (_gameOverPanel != null) _gameOverPanel.SetActive(true);

            // 2. Zatrzymujemy czas
            Time.timeScale = 0f;

            // 3. Czekamy 5 sekund czasu rzeczywistego (żeby gracz przeczytał napis)
            yield return new WaitForSecondsRealtime(5f);

            // 4. Resetujemy grę
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}