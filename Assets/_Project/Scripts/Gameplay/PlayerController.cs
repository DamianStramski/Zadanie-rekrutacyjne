using UnityEngine;
using Project.Core;

namespace Project.Gameplay
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private InputReader _inputReader;
        [SerializeField] private Transform _cameraTransform;

        [Header("Movement Settings")]
        [SerializeField] private float _moveSpeed = 4f;
        [SerializeField] private float _lookSensitivity = 0.15f;

        private CharacterController _controller;
        private Vector2 _moveInput;
        private Vector2 _lookInput;
        private float _cameraPitch = 0f;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            Cursor.lockState = CursorLockMode.Locked; // Blokujemy kursor w grze
        }

        private void OnEnable()
        {
            // Subskrybowanie eventów
            _inputReader.MoveEvent += (v) => _moveInput = v;
            _inputReader.LookEvent += (v) => _lookInput = v;
        }

        private void OnDisable()
        {
            // Odsubskrybowanie 
            _inputReader.MoveEvent -= (v) => _moveInput = v;
            _inputReader.LookEvent -= (v) => _lookInput = v;
        }

        private void Update()
        {
            HandleLook();
            HandleMovement();
        }

        private void HandleLook()
        {
            // Obrót postaci na boki
            transform.Rotate(Vector3.up * _lookInput.x * _lookSensitivity);

            // Obrót kamery góra/dół
            _cameraPitch -= _lookInput.y * _lookSensitivity;
            _cameraPitch = Mathf.Clamp(_cameraPitch, -85f, 85f);
            _cameraTransform.localRotation = Quaternion.Euler(_cameraPitch, 0, 0);
        }

        private void HandleMovement()
        {
            Vector3 move = transform.right * _moveInput.x + transform.forward * _moveInput.y;
            _controller.Move(move * _moveSpeed * Time.deltaTime);
        }
    }
}
