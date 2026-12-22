using PlayerCamera;
using Interaction;
using Movement;
using SO;
using States;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Source
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private InputActionAsset m_inputActionAsset;
        [SerializeField] private PlayerMovementView m_playerMovementView;
        [SerializeField] private PlayerCameraView m_playerCameraView;
        [SerializeField] private PlayerConfig m_playerConfig;
        [SerializeField] private InteractionConfig m_interactionConfig;
        [SerializeField] private InteractionView m_interactionView;

        private StateMachine m_stateMachine;

        private void Awake()
        {
            m_stateMachine = new StateMachine();
            InputActionMap playerActionMap = m_inputActionAsset.FindActionMap("Player");

            m_stateMachine.Register(new GamePlayState(
                m_playerMovementView,
                m_playerCameraView,
                playerActionMap,
                m_playerConfig,
                m_interactionConfig,
                m_interactionView));

            m_stateMachine.ChangeState<GamePlayState>();
        }

        private void Update()
        {
            m_stateMachine.Update();
        }

        private void OnDestroy()
        {
            m_stateMachine.PopState();
        }
    }
}