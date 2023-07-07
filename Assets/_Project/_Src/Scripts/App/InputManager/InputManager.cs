using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Gmtk23.Input
{
    public sealed class InputManager : Singleton<InputManager>
    {
        public Vector2 MoveInput { get; private set; }
        public Vector2 MoveInputNorm { get; private set; }

        private PlayerInputActions _inputActions;

        protected override void Awake()
        {
            base.Awake();

            _inputActions = new PlayerInputActions();

            _inputActions.Gameplay.Enable();

            _inputActions.Gameplay.Move.performed += OnMove;
            _inputActions.Gameplay.Move.canceled += OnMove;

            _inputActions.Gameplay.Debug.performed += OnDebug;
        }

        private void OnDisable()
        {
            _inputActions.Gameplay.Move.performed -= OnMove;
            _inputActions.Gameplay.Move.canceled -= OnMove;

            _inputActions.Gameplay.Debug.performed -= OnDebug;

            _inputActions.Gameplay.Disable();
        }

        private void OnMove(InputAction.CallbackContext ctx)
        {
            MoveInput = ctx.ReadValue<Vector2>();
            MoveInputNorm = MoveInput.normalized;
        }

        private void OnDebug(InputAction.CallbackContext ctx)
        {
            Application.targetFrameRate = Application.targetFrameRate switch
            {
                30 => 60,
                60 => 144,
                144 => -1,
                -1 => 30,
                _ => Application.targetFrameRate
            };

            Debug.Log(Application.targetFrameRate);
        }
    }
}
