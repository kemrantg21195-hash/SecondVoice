using PureEther.Player;
using PureEther.States.Interfaces;
using UnityEngine;

namespace PureEther.States
{
	public class GamePlayState : IGameState, IUpdatable
	{
		private PlayerController m_playerController;

		public GamePlayState(PlayerController playerController)
		{
			m_playerController = playerController;
		}

		public void Enter()
		{
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
			m_playerController.Enable();
		}

		public void Exit()
		{
			m_playerController.Disable();
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
		}

		public void Update()
		{
			m_playerController.Update();
		}
	}
}