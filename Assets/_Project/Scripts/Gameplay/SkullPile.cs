using Project.Core;
using UnityEngine;
using Project.UI;

namespace Project.Gameplay
{
    public class SkullPile : MonoBehaviour, IInteractable
    {
        public void Interact()
        {
            if (PlayerInventory.Instance.CanPickUp())
            {
                int current = PlayerInventory.Instance.AddPile();
                
                // Informacja dla gracza o postępie
                RiddleManager.Instance.DisplayRiddle($"Zebrałeś stos czaszek ({current}/5)", false);
                
                // Ten konkretny stos znika z mapy
                gameObject.SetActive(false); 
            }
            else
            {
                RiddleManager.Instance.DisplayRiddle("Nie uniesiesz więcej ofiar.", false);
            }
        }
    }
}