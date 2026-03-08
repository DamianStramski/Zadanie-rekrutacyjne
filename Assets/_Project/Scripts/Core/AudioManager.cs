using UnityEngine;
using System.Collections;
using DG.Tweening; // Wymagane dla DOTween

namespace Project.Core
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource _musicSource; // Zapętlona muzyka w tle
        [SerializeField] private AudioSource _sfxSource;   // Krótkie efekty dźwiękowe

        [Header("Audio Clips")]
        [SerializeField] private AudioClip _backgroundMusic;
        [SerializeField] private AudioClip _riddleSolvedSFX;
        [SerializeField] private AudioClip _victorySFX;
        [SerializeField] private AudioClip _gameOverSFX;

        [Header("Settings")]
        [SerializeField] private float _musicDefaultVolume = 1f; // Standardowa głośność muzyki
        [SerializeField] private float _duckedVolume = 0.2f;    // Głośność muzyki podczas SFX

        private void Awake()
        {
            // Singleton: gwarantuje, że w grze jest tylko jeden manager dźwięku
            if (Instance == null) 
            {
                Instance = this;
            }
            else 
            {
                Destroy(gameObject);
            }
        }

        // 1. Muzyka w tle - startuje po intro
        public void PlayBackgroundMusic()
        {
            if (_musicSource != null && _backgroundMusic != null)
            {
                _musicSource.clip = _backgroundMusic;
                _musicSource.loop = true;
                _musicSource.volume = _musicDefaultVolume; // Ustawienie głośności startowej
                _musicSource.Play();
            }
        }

        // 2. Całkowite zatrzymanie muzyki
        public void StopMusic() 
        {
            if (_musicSource != null) _musicSource.Stop();
        }

        // 3. Zarządzanie pauzą (wywoływane przez PauseManager)
        public void SetMusicPause(bool isPaused)
        {
            if (_musicSource == null) return;
            
            if (isPaused) _musicSource.Pause();
            else _musicSource.UnPause();
        }

        // 4. Dźwięk rozwiązania zagadki (z efektem ściszania muzyki tła)
        public void PlayRiddleSolved()
        {
            if (_sfxSource != null && _riddleSolvedSFX != null)
            {
                _sfxSource.PlayOneShot(_riddleSolvedSFX);
                
                // Odpalamy korutynę ściszania na czas trwania klipu
                StartCoroutine(DuckMusicRoutine(_riddleSolvedSFX.length));
            }
        }

        // Korutyna obsługująca płynne przejście głośności bez użycia problematycznego rozszerzenia
        private IEnumerator DuckMusicRoutine(float sfxDuration)
        {
            if (_musicSource == null) yield break;

            // Płynne ściszenie muzyki (trwa 0.5s)
            // Używamy DOTween.To, aby uniknąć błędów z brakującym rozszerzeniem DOFade
            DOTween.To(() => _musicSource.volume, x => _musicSource.volume = x, _duckedVolume, 0.5f);

            // Czekamy tyle, ile trwa dźwięk SFX
            yield return new WaitForSeconds(sfxDuration);

            // Płynny powrót do domyślnej głośności (trwa 1s)
            DOTween.To(() => _musicSource.volume, x => _musicSource.volume = x, _musicDefaultVolume, 1.0f);
        }

        // 5. Zwycięstwo - ucisza tło i gra fanfary
        public void PlayVictory() 
        { 
            StopMusic(); 
            if (_sfxSource != null && _victorySFX != null)
                _sfxSource.PlayOneShot(_victorySFX); 
        }

        // 6. Porażka - ucisza tło i gra dźwięk przegranej
        public void PlayGameOver() 
        { 
            StopMusic(); 
            if (_sfxSource != null && _gameOverSFX != null)
                _sfxSource.PlayOneShot(_gameOverSFX); 
        }
    }
}