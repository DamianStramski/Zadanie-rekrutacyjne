using UnityEngine;
using Project.UI;
using Project.Core;
using UnityEngine.SceneManagement;
using System.Collections;

namespace Project.Gameplay
{
    public class EndGamePedestal : MonoBehaviour, IInteractable
    {
        [SerializeField] private bool _isVictoryPedestal = false;
        private bool _isActivated = false;

        public void Interact()
        {
            if (_isActivated) return;
            _isActivated = true;

            if (_isVictoryPedestal)
            {
                StartCoroutine(EndSequence("Sukces: Gratulacje! Udało Ci się wydostać z sideł śmierci. Jesteś jednym z niewielu śmiałków którym się to udało! Więc teraz udaj się w dalszą wędrówkę i ciesz się życiem, które jeszcze masz! Ha!"));
            }
            else
            {
                StartCoroutine(EndSequence("Porażka: Game over! Śmierc dopadła Twoją duszę. Już teraz pozostaniesz w jej sidłach NA ZAWSZE!"));
            }
        }

        private IEnumerator EndSequence(string msg)
        {
            RiddleManager.Instance.ClearPersistentRiddle();

            Color winColor = Color.green;
            Color loseColor = new Color(0.6f, 0f, 1f); // Fioletowy 

        // Wysyłamy tekst wraz z kolorem
        if (_isVictoryPedestal)
        {
            RiddleManager.Instance.DisplayRiddle(msg, false, winColor);
        }
        else
        {
            RiddleManager.Instance.DisplayRiddle(msg, false, loseColor);
        }

        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
