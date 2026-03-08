using UnityEngine;
using Project.UI;
using Project.Core;
using System.Collections;

namespace Project.Gameplay
{
    public class PentagramTrigger : MonoBehaviour, IInteractable
    {
        [Header("Visual Effects")]
        public Light pentagramLight; 
        [SerializeField] private float _targetIntensity = 5f; 
        [SerializeField] private float _fadeDuration = 1f;

        [Header("Quest Settings")]
        [SerializeField] private int _requiredPiles = 5;

        private bool _isRiddleActive = false;
        public bool _isSacrificeDone { get; private set; } = false;

        private void Awake()
        {
            if (pentagramLight != null)
            {
                pentagramLight.intensity = 0;
                pentagramLight.color = Color.red; 
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player") && !_isRiddleActive)
            {
                _isRiddleActive = true;
                ActivatePentagram();
            }
        }

        private void ActivatePentagram()
        {
            if (pentagramLight != null) StartCoroutine(FadeLightIn());

            string riddle = "Teraz złóż śmierci ofiarę\n" +
                            "Z czaszek osób które dały wiarę\n" +
                            "Że opuszczą to miejsce bezboleśnie\n" +
                            "Lecz naraziły się śmierci za wcześnie";

            RiddleManager.Instance.DisplayRiddle(riddle, true);
        }

        public void Interact()
        {
            if (_isSacrificeDone) return;

            int currentPiles = PlayerInventory.Instance.GetPileCount();

            if (currentPiles >= _requiredPiles)
            {
                CompleteSacrifice();
            }
            else
            {
                RiddleManager.Instance.DisplayRiddle($"Twoja ofiara jest niekompletna. Masz {currentPiles}/{_requiredPiles} stosów.", false);
            }
        }

        private void CompleteSacrifice()
        {
            _isSacrificeDone = true;
            
            RiddleManager.Instance.ClearPersistentRiddle();

            RiddleManager.Instance.DisplayRiddle("Śmierć przyjęła ofiarę. Droga wolna.", false);

            // DODANY DŹWIĘK PO ROZWIĄZANIU ZAGADKI
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayRiddleSolved();
            }

            if (pentagramLight != null) 
            {
                StartCoroutine(FadeLightOut());
            }
        }

        private IEnumerator FadeLightIn()
        {
            float elapsed = 0;
            while (elapsed < _fadeDuration)
            {
                elapsed += Time.deltaTime;
                pentagramLight.intensity = Mathf.Lerp(0, _targetIntensity, elapsed / _fadeDuration);
                yield return null;
            }
            pentagramLight.intensity = _targetIntensity;
        }

        private IEnumerator FadeLightOut()
        {
            float elapsed = 0;
            float startIntensity = pentagramLight.intensity;

            while (elapsed < _fadeDuration)
            {
                elapsed += Time.deltaTime;
                pentagramLight.intensity = Mathf.Lerp(startIntensity, 0, elapsed / _fadeDuration);
                yield return null;
            }

            pentagramLight.intensity = 0;
            pentagramLight.enabled = false; 
            Debug.Log("[Pentagram] Światło wygaszone. Zagadka zakończona.");
        }
    }
}