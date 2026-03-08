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

        public void DisplayRiddle(string riddleText, bool isRiddle = false, Color? textColor = null)
        {
            StopAllCoroutines();
            _centerGroup.DOKill();
            _cornerGroup.DOKill();
            
            _centerText.color = textColor ?? Color.red; 

            StartCoroutine(RiddleRoutine(riddleText, isRiddle));
        }

        public void ClearPersistentRiddle()
        {
            if (_cornerText != null)
            {
                _cornerText.text = "";
                _cornerGroup.alpha = 0f; 
                _cornerGroup.DOKill();
            }
        }

        private IEnumerator RiddleRoutine(string text, bool isRiddle)
        {
            _centerText.text = text;
            _centerGroup.alpha = 1f; 

            yield return new WaitForSeconds(4f);

            _centerGroup.alpha = 0f;

            if (isRiddle)
            {
                _cornerText.text = text;
                _cornerGroup.alpha = 1f;
            }
        }
    }
}