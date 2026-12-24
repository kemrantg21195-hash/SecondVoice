using PlayerCamera;
using Interaction;
using Movement;
using PureEther.States.Interfaces;
using SO;
using States.Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;

namespace States
{
    public class GamePlayState : IGameState, IActivate, IUpdatable
    {
        private readonly InputActionMap m_actionMap;
        private readonly PlayerMovementModel m_playerMovementModel;
        private readonly PlayerMovementController m_playerMovementController;
        private readonly PlayerCameraModel m_playerCameraModel;
        private readonly PlayerCameraController m_playerCameraController;
        private readonly InteractionModel m_interactionModel;
        private readonly InteractionController m_interactionController;

        public GamePlayState(
            PlayerMovementView playerMovementView,
            PlayerCameraView playerCameraView,
            InputActionMap actionMap,
            PlayerConfig playerConfig,
            InteractionConfig interactionConfig,
            InteractionView interactionView)
        {
            m_actionMap = actionMap;

            m_playerMovementModel = new PlayerMovementModel(playerConfig);
            m_playerMovementController = new PlayerMovementController(
                m_playerMovementModel,
                playerMovementView,
                m_actionMap);

            m_playerCameraModel = new PlayerCameraModel(playerConfig);
            m_playerCameraController = new PlayerCameraController(
                m_playerCameraModel,
                playerCameraView,
                m_playerMovementModel,
                playerMovementView,
                m_actionMap);

            m_interactionModel = new InteractionModel(interactionConfig);
            m_interactionController = new InteractionController(
                m_interactionModel,
                interactionView,
                playerCameraView);
        }

        public void Enter()
        {
            m_playerMovementController.Enter();
            m_playerCameraController.Enter();
            m_interactionController.Enter();
        }

        public void Exit()
        {
            m_playerMovementController.Exit();
            m_playerCameraController.Exit();
            m_interactionController.Exit();
        }

        public void Activate()
        {
            m_actionMap.Enable();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void Deactivate()
        {
            m_actionMap.Disable();
            m_interactionController.Clear();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void Update()
        {
            m_playerMovementController.Update();
            m_playerCameraController.Update();
            m_interactionController.Update();
        }
    }
}