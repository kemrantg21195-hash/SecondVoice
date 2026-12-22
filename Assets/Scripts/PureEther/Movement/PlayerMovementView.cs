using UnityEngine;

namespace PureEther.Player
{
	[RequireComponent(typeof(CharacterController))]
	public class PlayerView : MonoBehaviour
	{
		[SerializeField] private CharacterController m_characterController;
		[SerializeField] private Transform m_cameraTransform;

		private PlayerMovementModel m_movementModel;
		private Vector3 m_initialCameraLocalPosition;

		public void Initialize(PlayerMovementModel movementModel)
		{
			m_movementModel = movementModel;
			m_movementModel.IsGrounded = m_characterController.isGrounded;
			m_initialCameraLocalPosition = m_cameraTransform.localPosition;

			m_movementModel.OnMoveRequested += HandleMoveRequested;
			m_movementModel.OnRotationChanged += HandleRotationChanged;
			m_movementModel.OnCameraBobChanged += HandleCameraBobChanged;
		}

		private void OnDestroy()
		{
			if (m_movementModel != null)
			{
				m_movementModel.OnMoveRequested -= HandleMoveRequested;
				m_movementModel.OnRotationChanged -= HandleRotationChanged;
				m_movementModel.OnCameraBobChanged -= HandleCameraBobChanged;
			}
		}

		private void HandleMoveRequested(Vector3 motion)
		{
			m_characterController.Move(motion);
			m_movementModel.IsGrounded = m_characterController.isGrounded;
		}

		private void HandleRotationChanged(float yaw, float pitch)
		{
			transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
			m_cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
		}

		private void HandleCameraBobChanged(Vector3 bobOffset)
		{
			m_cameraTransform.localPosition = m_initialCameraLocalPosition + bobOffset;
		}
	}
}