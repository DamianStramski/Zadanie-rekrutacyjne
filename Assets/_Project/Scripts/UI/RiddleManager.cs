using UnityEngine;
using TMPro;
using DG.Tweening; //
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

            // Startujemy z zerową przezroczystością
            _centerGroup.alpha = 0;
            _cornerGroup.alpha = 0;
        }

        public void DisplayRiddle(string riddleText)
        {
            StopAllCoroutines();
            StartCoroutine(RiddleRoutine(riddleText));
        }

        private IEnumerator RiddleRoutine(string text)
        {
            _cornerGroup.alpha = 0;
            _centerText.text = text;
            
            // Pojawianie się na środku
            DOTween.To(() => _centerGroup.alpha, x => _centerGroup.alpha = x, 1f, 0.5f);

            yield return new WaitForSeconds(10f);

            // Znikanie środka
            DOTween.To(() => _centerGroup.alpha, x => _centerGroup.alpha = x, 0f, 0.5f);
            
            _cornerText.text = text;
            
            // Pojawianie się w rogu
            DOTween.To(() => _cornerGroup.alpha, x => _cornerGroup.alpha = x, 1f, 0.5f);
        }
    }
}