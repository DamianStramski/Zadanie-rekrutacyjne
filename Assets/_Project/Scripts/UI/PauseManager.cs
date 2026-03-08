using UnityEngine;

namespace Project.UI
{
    public class PauseManager : MonoBehaviour
    {
        [SerializeField] private GameObject _pauseCanvas;
        [SerializeField] private GameObject _playerObject;
        private bool _isPaused = false;
        private bool _canPause = false; // Flaga bezpieczeństwa

        public void NotifyGameStarted() 
        {
            _canPause = true; 
            Debug.Log("SYSTEM PAUZY AKTYWOWANY");
        }

        void Update()
        {
            // Jeśli gra się zaczęła i nacisnąłeś ESC
            if (_canPause && Input.GetKeyDown(KeyCode.Escape))
            {
                if (_isPaused) ResumeGame();
                else PauseGame();
            }
        }

        public void PauseGame()
        {
            _isPaused = true;
            _pauseCanvas.SetActive(true); // Pokazuje napis PAUSE
            Time.timeScale = 0f;          // Zatrzymuje czas
            
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            SetPlayerState(false);
        }

        public void ResumeGame()
        {
            _isPaused = false;
            _pauseCanvas.SetActive(false); // Chowa napis PAUSE
            Time.timeScale = 1f;           // Wznawia czas
            
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            SetPlayerState(true);
        }

        private void SetPlayerState(bool state)
        {
            if (_playerObject == null) return;
            // Wyłączamy/Włączamy skrypty chodzenia i kamery
            var scripts = _playerObject.GetComponentsInChildren<MonoBehaviour>();
            foreach (var s in scripts) 
            {
                // Nie wyłączamy managerów UI!
                if (s != this && s.gameObject.tag != "UI") s.enabled = state;
            }
        }
    }
}