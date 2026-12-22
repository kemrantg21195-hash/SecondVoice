using PureEther.States.Interfaces;
using UnityEngine;

namespace Interaction
{
    public class InteractableObjectView : MonoBehaviour, IInteractable
    {
        [SerializeField] private string m_actionText = "ИЗУЧИТЬ";
        [SerializeField] private bool m_canInteract = true;

        public string ActionText => m_actionText;
        public bool CanInteract => m_canInteract;
    }
}