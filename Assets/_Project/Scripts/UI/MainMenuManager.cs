using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project.UI
{
    public class MainMenuManager : MonoBehaviour
    {
        [Header("UI Panels")]
        [SerializeField] private GameObject _menuPanel;

        [Header("Player Object")]
        [SerializeField] private GameObject _playerObject;

        private void Awake()
        {
            ShowMenu();
        }

        public void StartGame()
        {
            _menuPanel.SetActive(false);
            Time.timeScale = 1f;

            if (_playerObject != null)
            {
                var components = _playerObject.GetComponents<MonoBehaviour>();
                foreach (var comp in components) comp.enabled = true;
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void ExitGame()
        {
            Debug.Log("Zamykanie gry...");

            #if UNITY_EDITOR
                // Zatrzymuje tryb Play w edytorze
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                // Zamyka skompilowaną aplikację (.exe)
                Application.Quit();
            #endif
        }

        private void ShowMenu()
        {
            Time.timeScale = 0f;
            _menuPanel.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (_playerObject != null)
            {
                var components = _playerObject.GetComponents<MonoBehaviour>();
                foreach (var comp in components) comp.enabled = false;
            }
        }
    }
}