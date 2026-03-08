using UnityEngine;

namespace Project.UI
{
    public class MainMenuManager : MonoBehaviour
    {
        [Header("UI Panels")]
        [SerializeField] private GameObject _menuPanel;


        [Header("Player Object")]
        [SerializeField] private GameObject _playerObject; 

        [Header("Pause System")]
        [SerializeField] private PauseManager _pauseManager;

        private bool _isGameStarted = false;

        private void Awake()
        {
            _isGameStarted = false;
            ShowMenu();
        }

        private void Update()
        {
            // DOPÓKI gra nie wystartuje, wymuszamy widoczność myszy
            if (!_isGameStarted)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }

        public void StartGame()
        {
            Debug.Log("PRZYCISK START KLIKNIĘTY!"); // To musi się pojawić w konsoli
            
            _isGameStarted = true;
            _menuPanel.SetActive(false);
            Time.timeScale = 1f;

            if (_playerObject != null)
            {
                var components = _playerObject.GetComponentsInChildren<MonoBehaviour>();
                foreach (var comp in components)
                {
                    if (comp != this) comp.enabled = true;
                }
            }

            if (_pauseManager != null) 
            {
                _pauseManager.NotifyGameStarted();
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;


        }

        public void ExitGame()
        {
            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif
        }

        private void ShowMenu()
        {
            Time.timeScale = 0f;
            _menuPanel.SetActive(true);
            
            if (_playerObject != null)
            {
                var components = _playerObject.GetComponentsInChildren<MonoBehaviour>();
                foreach (var comp in components)
                {
                    if (comp != this) comp.enabled = false;
                }
            }
        }
    }
}