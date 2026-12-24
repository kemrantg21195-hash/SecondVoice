using PureEther.States.Interfaces;
using SO;
using UnityEngine;

namespace Interaction
{
    public class InteractionModel
    {
        public IInteractable CurrentTarget => m_currentTarget;
        public float InteractionDistance => m_interactionConfig.InteractionDistance;
        public LayerMask InteractionLayer => m_interactionConfig.InteractionLayer;

        private readonly InteractionConfig m_interactionConfig;
        private IInteractable m_currentTarget;

        public InteractionModel(InteractionConfig interactionConfig)
        {
            m_interactionConfig = interactionConfig;
        }

        public void SetTarget(IInteractable target)
        {
            m_currentTarget = target;
        }

        public void ClearTarget()
        {
            m_currentTarget = null;
        }
    }
}