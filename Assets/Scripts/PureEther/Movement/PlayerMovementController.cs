using States.Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Movement
{
    public class PlayerMovementController : IController
    {
        private readonly PlayerMovementModel m_playerMovementModel;
        private readonly PlayerMovementView m_playerMovementView;
        private readonly InputAction m_moveAction;
        private readonly InputAction m_sprintAction;
        private readonly InputAction m_jumpAction;

        public PlayerMovementController(
            PlayerMovementModel playerMovementModel,
            PlayerMovementView playerMovementView,
            InputActionMap inputActionMap)
        {
            m_playerMovementModel = playerMovementModel;
            m_playerMovementView = playerMovementView;

            m_moveAction = inputActionMap.FindAction("Move");
            m_sprintAction = inputActionMap.FindAction("Sprint");
            m_jumpAction = inputActionMap.FindAction("Jump");
        }

        public void Enter()
        {
        }

        public void Update()
        {
            Vector2 moveInput = m_moveAction.ReadValue<Vector2>();
            bool isSprintPressed = m_sprintAction.IsPressed();
            bool isJumpPressed = m_jumpAction.WasPressedThisFrame();

            Vector3 movement = m_playerMovementModel.GetMovement(
                moveInput,
                m_playerMovementView.Forward,
                m_playerMovementView.Right,
                m_playerMovementView.IsGrounded,
                isSprintPressed,
                isJumpPressed,
                Time.deltaTime);

            m_playerMovementView.Move(movement);
        }

        public void Exit()
        {
        }
    }
}