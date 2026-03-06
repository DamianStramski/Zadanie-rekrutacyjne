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
        [SerializeField] private float _walkSpeed = 4f;
        [SerializeField] private float _sprintSpeed = 7f;
        [SerializeField] private float _lookSensitivity = 0.15f;
        
        [Header("Physics Settings")]
        [SerializeField] private float _gravity = -19.62f; // Silniejsza grawitacja dla lepszego feelingu
        [SerializeField] private float _jumpHeight = 1.2f;

        private CharacterController _controller;
        private Vector2 _moveInput;
        private Vector2 _lookInput;
        private Vector3 _velocity; // Przechowuje pęd pionowy (grawitacja/skok)
        private float _cameraPitch = 0f;
        private bool _isGrounded;
        private float _currentSpeed;

        private void Awake()
        {
            _currentSpeed = _walkSpeed;
            _controller = GetComponent<CharacterController>();
            Cursor.lockState = CursorLockMode.Locked;
        }

        private void OnEnable()
        {
            _inputReader.MoveEvent += HandleMoveInput;
            _inputReader.SprintEvent += HandleSprint;
            _inputReader.LookEvent += HandleLookInput;
            _inputReader.JumpEvent += HandleJump; // Subskrypcja skoku
        }

        private void OnDisable()
        {
            _inputReader.MoveEvent -= HandleMoveInput;
            _inputReader.SprintEvent -= HandleSprint;
            _inputReader.LookEvent -= HandleLookInput;
            _inputReader.JumpEvent -= HandleJump; // Odsubskrybowanie
        }

        private void HandleMoveInput(Vector2 input) => _moveInput = input;
        private void HandleLookInput(Vector2 input) => _lookInput = input;
        
        private void HandleJump()
        {
            if (_isGrounded)
            {
                // Wzór na siłę skoku: sqrt(h * -2 * g)
                _velocity.y = Mathf.Sqrt(_jumpHeight * -2f * _gravity);
            }
        }
        private void HandleSprint(bool isSprinting)
        {
            _currentSpeed = isSprinting ? _sprintSpeed : _walkSpeed;
        }

        private void Update()
        {
            _isGrounded = _controller.isGrounded;
            
            // Resetowanie grawitacji, gdy jesteśmy na ziemi
            if (_isGrounded && _velocity.y < 0)
            {
                _velocity.y = -2f; 
            }

            HandleLook();
            HandleMovement();
            ApplyGravity();
        }

        private void HandleLook()
        {   
            if (_cameraTransform == null) return;

            transform.Rotate(Vector3.up * _lookInput.x * _lookSensitivity);
            _cameraPitch -= _lookInput.y * _lookSensitivity;
            _cameraPitch = Mathf.Clamp(_cameraPitch, -89f, 89f);
            _cameraTransform.localRotation = Quaternion.Euler(_cameraPitch, 0f, 0f);
        }

        private void HandleMovement()
        {
            Vector3 move = transform.right * _moveInput.x + transform.forward * _moveInput.y;
            _controller.Move(move * _currentSpeed * Time.deltaTime);
        }

        private void ApplyGravity()
        {
            // Aplikowanie grawitacji do prędkości pionowej
            _velocity.y += _gravity * Time.deltaTime;
            // Przesunięcie kontrolera o wektor prędkości (grawitacja)
            _controller.Move(_velocity * Time.deltaTime);
        }
    }
}