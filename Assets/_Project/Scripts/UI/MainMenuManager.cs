using UnityEngine;
using System.Collections;
using Project.Core;

namespace Project.UI
{
    public class MainMenuManager : MonoBehaviour
    {
        [Header("UI Panels")]
        [SerializeField] private GameObject _menuPanel;
        [SerializeField] private GameObject _introPanel;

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
            // DOPÓKI gra nie wystartuje (również w trakcie intro), wymuszamy widoczność myszy
            if (!_isGameStarted)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }

        public void StartGame()
        {
            Debug.Log("PRZYCISK START KLIKNIĘTY! Odpalam sekwencję intro..."); 
            
            // Tylko chowamy menu i odpalamy korutynę. 
            // Cała reszta "odblokowania" jest teraz w UnlockGameplay.
            _menuPanel.SetActive(false);
            StartCoroutine(IntroSequence());
        }

        private IEnumerator IntroSequence()
        {
            // 1. Pokazujemy tekst wprowadzający
            if (_introPanel != null) _introPanel.SetActive(true);

            // 2. Czekamy 10 sekund czasu rzeczywistego
            yield return new WaitForSecondsRealtime(10f);

            // 3. Chowamy intro i faktycznie odpalamy grę
            if (_introPanel != null) _introPanel.SetActive(false);
            UnlockGameplay();
        }

        private void UnlockGameplay()
        {
            // Gra rusza
            _isGameStarted = true; 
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
            
            Debug.Log("Gra faktycznie się zaczęła - gracz odblokowany!");
            StartCoroutine(TriggerFirstRiddle());

            if (TimerManager.Instance != null) TimerManager.Instance.StartTimer();
            
            if (AudioManager.Instance != null) 
            {
                AudioManager.Instance.PlayBackgroundMusic();
            }
           if (AudioManager.Instance != null) 
    {
        Debug.Log("KOD: Wydaję polecenie zagrania muzyki!"); // DODAJ TO
        AudioManager.Instance.PlayBackgroundMusic();
    }
    else 
    {
        Debug.LogError("KOD: Nie widzę AudioManagera! Sprawdź czy jest na scenie.");
    } 
        }

        private IEnumerator TriggerFirstRiddle()
{
    yield return new WaitForSeconds(2f); // Chwila oddechu dla gracza
    
    if (RiddleManager.Instance != null)
    {
        // Używamy isRiddle = true, żeby tekst został w rogu (CornerText)
        RiddleManager.Instance.DisplayRiddle(
            "Wypełnij tą komnatę światłością\nAby nie plugawiła swą ciemnością!", 
            true
        );
    }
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