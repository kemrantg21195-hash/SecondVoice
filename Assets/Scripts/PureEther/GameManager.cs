using PureEther.Player;
using PureEther.States;
using UnityEngine;

namespace PureEther
{
	public class GameManager : MonoBehaviour
	{
		[Header("Player References")]
		[SerializeField] private CharacterController m_playerController;
		[SerializeField] private Transform m_cameraTransform;

		[Header("Camera Settings")]
		[SerializeField] private float m_mouseSensitivity = 2f;
		[SerializeField] private float m_minVerticalAngle = -85f;
		[SerializeField] private float m_maxVerticalAngle = 85f;

		[Header("Movement Settings")]
		[SerializeField] private float m_walkSpeed = 5f;
		[SerializeField] private float m_sprintSpeed = 8.5f;
		[SerializeField] private float m_jumpHeight = 1.4f;
		[SerializeField] private float m_gravity = -19.62f;

		private StateMachine m_stateMachine;

		private void Awake()
		{
			m_stateMachine = new StateMachine();

			var firstPersonCamera = new FirstPersonCamera(
				m_playerController.transform,
				m_cameraTransform,
				m_mouseSensitivity,
				m_minVerticalAngle,
				m_maxVerticalAngle);

			var playerMover = new PlayerMover(
				m_playerController,
				m_walkSpeed,
				m_sprintSpeed,
				m_jumpHeight,
				m_gravity);

			var gamePlayState = new GamePlayState(
				firstPersonCamera,
				playerMover);

			m_stateMachine.AddState(gamePlayState);
		}

		private void Start()
		{
			m_stateMachine.ChangeState<GamePlayState>();
		}

		private void Update()
		{
			m_stateMachine.Update();
		}

		private void FixedUpdate()
		{
			m_stateMachine.FixedUpdate();
		}
	}
}