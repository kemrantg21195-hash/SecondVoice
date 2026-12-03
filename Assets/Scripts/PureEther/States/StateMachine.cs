using System;
using System.Collections.Generic;
using PureEther.States.Interfaces;

namespace PureEther.States
{
	public class StateMachine
	{
		private Dictionary<Type, IGameState> m_states = new();
		private IGameState m_currentState;

		public void AddState<T>(T state) where T : IGameState
		{
			m_states[typeof(T)] = state;
		}

		public void ChangeState<T>() where T : IGameState
		{
			if (!m_states.TryGetValue(typeof(T), out IGameState nextState))
			{
				return;
			}

			m_currentState?.Exit();
			m_currentState = nextState;
			m_currentState.Enter();
		}

		public void Update()
		{
			if (m_currentState is IUpdatable updatable)
			{
				updatable.Update();
			}
		}

		public void FixedUpdate()
		{
			if (m_currentState is IFixedUpdatable fixedUpdatable)
			{
				fixedUpdatable.FixedUpdate();
			}
		}
	}
}