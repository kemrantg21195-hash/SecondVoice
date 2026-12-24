using Movement;
using States.Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PlayerCamera
{
    public class PlayerCameraController : IController
    {
        private readonly PlayerCameraModel m_playerCameraModel;
        private readonly PlayerCameraView m_playerCameraView;
        private readonly PlayerMovementModel m_playerMovementModel;
        private readonly PlayerMovementView m_playerMovementView;
        private readonly InputAction m_lookAction;

        public PlayerCameraController(
            PlayerCameraModel playerCameraModel,
            PlayerCameraView playerCameraView,
            PlayerMovementModel playerMovementModel,
            PlayerMovementView playerMovementView,
            InputActionMap inputActionMap)
        {
            m_playerCameraModel = playerCameraModel;
            m_playerCameraView = playerCameraView;
            m_playerMovementModel = playerMovementModel;
            m_playerMovementView = playerMovementView;

            m_lookAction = inputActionMap.FindAction("Look");
        }

        public void Enter()
        {
            m_playerCameraModel.SetInitialYaw(m_playerMovementView.Yaw);
        }

        public void Update()
        {
            Vector2 lookInput = m_lookAction.ReadValue<Vector2>();
            m_playerCameraModel.UpdateRotation(lookInput);

            m_playerMovementView.SetYaw(m_playerCameraModel.Yaw);
            m_playerCameraView.SetPitch(m_playerCameraModel.Pitch);

            Vector3 bobPosition = m_playerCameraModel.GetHeadBobPosition(
                m_playerCameraView.DefaultLocalPosition,
                m_playerCameraView.CurrentLocalPosition,
                m_playerMovementModel.IsMoving,
                m_playerMovementModel.IsSprinting,
                m_playerMovementView.IsGrounded,
                Time.deltaTime);

            m_playerCameraView.SetLocalPosition(bobPosition);
        }

        public void Exit()
        {
        }
    }
}