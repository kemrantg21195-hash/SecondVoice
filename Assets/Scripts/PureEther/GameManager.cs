using PureEther.Player;
using PureEther.States;
using UnityEngine;

namespace PureEther
{
	public class GameManager : MonoBehaviour
	{
		[Header("Игрок")]
		[SerializeField] private PlayerView m_playerView;

		[Header("Камера")]
		[SerializeField] private float m_mouseSensitivity = 0.1f;
		[SerializeField] private float m_minVerticalAngle = -85f;
		[SerializeField] private float m_maxVerticalAngle = 85f;

		[Header("Движение")]
		[SerializeField] private float m_walkSpeed = 5f;
		[SerializeField] private float m_sprintSpeed = 8.5f;
		[SerializeField] private float m_jumpHeight = 1.4f;
		[SerializeField] private float m_gravity = -19.62f;

		[Header("Покачивание камеры")]
		[SerializeField] private float m_walkBobFrequency = 10f;
		[SerializeField] private float m_walkBobAmplitude = 0.04f;
		[SerializeField] private float m_sprintBobFrequency = 14f;
		[SerializeField] private float m_sprintBobAmplitude = 0.08f;
		[SerializeField] private float m_bobReturnSpeed = 8f;

		private StateMachine m_stateMachine;

		private void Awake()
		{
			m_stateMachine = new StateMachine();

			var playerModel = new PlayerModel(
				m_walkSpeed,
				m_sprintSpeed,
				m_jumpHeight,
				m_gravity,
				m_mouseSensitivity,
				m_minVerticalAngle,
				m_maxVerticalAngle,
				m_walkBobFrequency,
				m_walkBobAmplitude,
				m_sprintBobFrequency,
				m_sprintBobAmplitude,
				m_bobReturnSpeed);

			m_playerView.Initialize(playerModel);

			var playerController = new PlayerController(playerModel);
			var gamePlayState = new GamePlayState(playerController);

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