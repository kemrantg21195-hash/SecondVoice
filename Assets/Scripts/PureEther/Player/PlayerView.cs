using UnityEngine;

namespace PureEther.Player
{
	[RequireComponent(typeof(CharacterController))]
	public class PlayerView : MonoBehaviour
	{
		[SerializeField] private CharacterController m_characterController;
		[SerializeField] private Transform m_cameraTransform;

		private PlayerModel m_model;

		public void Initialize(PlayerModel model)
		{
			m_model = model;
			m_model.IsGrounded = m_characterController.isGrounded;

			m_model.OnMoveRequested += HandleMoveRequested;
			m_model.OnRotationChanged += HandleRotationChanged;
		}

		private void OnDestroy()
		{
			if (m_model != null)
			{
				m_model.OnMoveRequested -= HandleMoveRequested;
				m_model.OnRotationChanged -= HandleRotationChanged;
			}
		}

		private void HandleMoveRequested(Vector3 motion)
		{
			m_characterController.Move(motion);
			m_model.IsGrounded = m_characterController.isGrounded;
		}

		private void HandleRotationChanged(float yaw, float pitch)
		{
			transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
			m_cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
		}
	}
}