using UnityEngine;
using UnityEngine.SceneManagement;
using Project.Core;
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
            
            if (AudioManager.Instance != null) AudioManager.Instance.PlayGameOver();

            // 1. Pokazujemy panel przegranej
            if (_gameOverPanel != null) _gameOverPanel.SetActive(true);

            // 2. Zatrzymujemy czas
            Time.timeScale = 0f;

            // 3. Czekamy 20 sekund czasu rzeczywistego 
            yield return new WaitForSecondsRealtime(20f);

            // 4. Resetujemy grę
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        }
    }
}