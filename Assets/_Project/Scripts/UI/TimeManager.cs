using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

namespace Project.UI
{
    public class TimerManager : MonoBehaviour
    {
        public static TimerManager Instance { get; private set; }

        [Header("UI References")]
        [SerializeField] private GameObject _timerDisplayObject; // Obiekt w rogu (np. Panel z tekstem)
        [SerializeField] private TextMeshProUGUI _timerText;
        [SerializeField] private GameObject _gameOverPanel;

        [Header("Ustawienia")]
        [SerializeField] private float _timeLimitInMinutes = 10f;

        private float _currentTime;
        private bool _isRunning = false;

        private void Awake()
        {
            // Singleton do łatwego dostępu
            if (Instance == null) Instance = this;
            
            // Przygotowanie stanu początkowego
            _timerDisplayObject.SetActive(false);
            _gameOverPanel.SetActive(false);
            _currentTime = _timeLimitInMinutes * 60f;
        }

        public void StartTimer()
        {
            _isRunning = true;
            _timerDisplayObject.SetActive(true);
            UpdateDisplay();
        }

        public void SetTimerVisibility(bool isVisible)
        {
            // Wywoływane przez PauseManager
            if (_isRunning) _timerDisplayObject.SetActive(isVisible);
        }

        private void Update()
        {
            // Czas odlicza tylko gdy gra ruszyła i nie ma pauzy (Time.timeScale > 0)
            if (!_isRunning || Time.timeScale <= 0) return;

            if (_currentTime > 0)
            {
                _currentTime -= Time.deltaTime;
                UpdateDisplay();
            }
            else
            {
                _currentTime = 0;
                UpdateDisplay();
                _isRunning = false;
                StartCoroutine(GameOverSequence());
            }
        }

        private void UpdateDisplay()
        {
            int minutes = Mathf.FloorToInt(_currentTime / 60);
            int seconds = Mathf.FloorToInt(_currentTime % 60);
            _timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }

        private IEnumerator GameOverSequence()
        {
            _timerDisplayObject.SetActive(false);
            _gameOverPanel.SetActive(true);
            
            // Zatrzymujemy czas całkowicie
            Time.timeScale = 0f;

            // Czekamy 5 sekund czasu rzeczywistego, żeby gracz zobaczył napis
            yield return new WaitForSecondsRealtime(5f);

            // Powrót do menu głównego (restart sceny)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}