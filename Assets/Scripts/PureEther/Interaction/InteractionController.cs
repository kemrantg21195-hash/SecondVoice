using PlayerCamera;
using PureEther.States.Interfaces;
using States.Interfaces;
using UnityEngine;

namespace Interaction
{
    public class InteractionController : IController
    {
        private readonly InteractionModel m_interactionModel;
        private readonly InteractionView m_interactionView;
        private readonly PlayerCameraView m_playerCameraView;

        public InteractionController(
            InteractionModel interactionModel,
            InteractionView interactionView,
            PlayerCameraView playerCameraView)
        {
            m_interactionModel = interactionModel;
            m_interactionView = interactionView;
            m_playerCameraView = playerCameraView;
        }

        public void Enter()
        {
            Clear();
        }

        public void Update()
        {
            Ray ray = m_playerCameraView.GetCenterRay();
            IInteractable target = null;

            if (Physics.Raycast(
                ray,
                out RaycastHit hit,
                m_interactionModel.InteractionDistance,
                m_interactionModel.InteractionLayer,
                QueryTriggerInteraction.Ignore))
            {
                IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();
                if (interactable != null && interactable.CanInteract)
                {
                    target = interactable;
                }
            }

            UpdateTarget(target);
        }

        public void Clear()
        {
            m_interactionModel.ClearTarget();
            m_interactionView.Hide();
        }

        public void Exit()
        {
            Clear();
        }

        private void UpdateTarget(IInteractable target)
        {
            if (m_interactionModel.CurrentTarget == target)
            {
                return;
            }

            m_interactionModel.SetTarget(target);

            if (target != null)
            {
                m_interactionView.Show(target.ActionText);
            }
            else
            {
                m_interactionView.Hide();
            }
        }
    }
}