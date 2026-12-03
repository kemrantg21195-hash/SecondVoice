using PureEther.Player;
using PureEther.States.Interfaces;
using UnityEngine;

namespace PureEther.States
{
	public class GamePlayState : IGameState, IUpdatable
	{
		private FirstPersonCamera m_firstPersonCamera;
		private PlayerMover m_playerMover;

		public GamePlayState(
			FirstPersonCamera firstPersonCamera,
			PlayerMover playerMover)
		{
			m_firstPersonCamera = firstPersonCamera;
			m_playerMover = playerMover;
		}

		public void Enter()
		{
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
		}

		public void Exit()
		{
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
		}

		public void Update()
		{
			m_firstPersonCamera.Update();
			m_playerMover.Update();
		}
	}
}