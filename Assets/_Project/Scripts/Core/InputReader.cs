using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Project.Core
{
    // Tworzymy ScriptableObject, który będzie dostępny w całym projekcie
    [CreateAssetMenu(fileName = "InputReader", menuName = "Project/Input Reader")]
    public class InputReader : ScriptableObject, GameInput.IGameplayActions
    {
        private GameInput _gameInput;

        // Eventy, do których będą podpinać się inne skrypty (np. gracz)
        public event Action<Vector2> MoveEvent = delegate { };
        public event Action<Vector2> LookEvent = delegate { };
        public event Action InteractEvent = delegate { };
        public event Action JumpEvent = delegate { };
        public event Action<bool> SprintEvent = delegate { };

        private void OnEnable()
        {
            if (_gameInput == null)
            {
                _gameInput = new GameInput();
                _gameInput.Gameplay.SetCallbacks(this);
            }
            _gameInput.Gameplay.Enable();
        }

        private void OnDisable()
        {
            _gameInput.Gameplay.Disable();
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            MoveEvent.Invoke(context.ReadValue<Vector2>());
        }
        
        public void OnLook(InputAction.CallbackContext context)
        {
            LookEvent.Invoke(context.ReadValue<Vector2>());
        } 

        public void OnInteract(InputAction.CallbackContext context)
        {
            // Reagujemy tylko na naciśnięcie (performed), nie na puszczenie klawisza
            if (context.performed)
            {
                InteractEvent.Invoke();
            }
        }
        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.performed) JumpEvent.Invoke();
        }
        public void OnSprint(InputAction.CallbackContext context)
        {
            if (context.performed) SprintEvent.Invoke(true);
            else if (context.canceled) SprintEvent.Invoke(false);
        }
    }
}