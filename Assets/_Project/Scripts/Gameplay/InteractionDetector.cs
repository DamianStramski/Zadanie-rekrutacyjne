using UnityEngine;
using Project.Core; 

namespace Project.Gameplay
{
    public class InteractionDetector : MonoBehaviour 
    {
        [Header("References")]
        [SerializeField] private InputReader _inputReader;
        [SerializeField] private Transform _cameraTransform;

        [Header("Settings")]
        [SerializeField] private float _interactionDistance = 3f;
        [SerializeField] private LayerMask _interactableLayer;

        private void OnEnable()
        {
            if (_inputReader != null)
                _inputReader.InteractEvent += PerformInteraction; // Subskrypcja
        }

        private void OnDisable()
        {
            if (_inputReader != null)
                _inputReader.InteractEvent -= PerformInteraction; // Odsubskrybowanie
        }

        private void PerformInteraction()
        {
            Ray ray = new Ray(_cameraTransform.position, _cameraTransform.forward);
            
            if (Physics.Raycast(ray, out RaycastHit hit, _interactionDistance, _interactableLayer))
            {
                if (hit.collider.TryGetComponent(out IInteractable interactable))
                {
                    interactable.Interact();
                }
            }
        }
    }
}