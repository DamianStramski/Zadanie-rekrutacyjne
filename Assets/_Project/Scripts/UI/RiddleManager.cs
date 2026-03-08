using UnityEngine;
using TMPro;
using DG.Tweening;
using System.Collections;

namespace Project.UI
{
    public class RiddleManager : MonoBehaviour
    {
        public static RiddleManager Instance { get; private set; }

        [Header("Texts")]
        [SerializeField] private TextMeshProUGUI _centerText;
        [SerializeField] private TextMeshProUGUI _cornerText;

        [Header("Canvas Groups")]
        [SerializeField] private CanvasGroup _centerGroup;
        [SerializeField] private CanvasGroup _cornerGroup;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);

            DOTween.Init();
            _centerGroup.alpha = 0;
            _cornerGroup.alpha = 0;
        }

        // Dodajemy parametr bool 'isRiddle'
        public void DisplayRiddle(string riddleText, bool isRiddle = false)
        {
            StopAllCoroutines();
            _centerGroup.DOKill();
            _cornerGroup.DOKill();
            
            StartCoroutine(RiddleRoutine(riddleText, isRiddle));
        }

        private IEnumerator RiddleRoutine(string text, bool isRiddle)
{
    Debug.Log($"[RiddleManager] START KORUTYNY dla: {text}");
    
    // 1. Wymuszamy tekst
    _centerText.text = text;
    
    // 2. CHAMSKIE WYMUSZENIE ALPHY NA 1 (Bez animacji!)
    // Jeśli to nie zadziała, to znaczy że patrzysz na zły obiekt w Inspektorze
    _centerGroup.alpha = 1f; 
    Debug.Log("[RiddleManager] Alpha ustawiona ręcznie na 1.0! Sprawdź Inspektor!");

    yield return new WaitForSeconds(4f);

    // 3. Znikanie
    _centerGroup.alpha = 0f;
    Debug.Log("[RiddleManager] Alpha ustawiona ręcznie na 0.0!");

    if (isRiddle)
    {
        _cornerText.text = text;
        _cornerGroup.alpha = 1f;
    }
}
    }
}