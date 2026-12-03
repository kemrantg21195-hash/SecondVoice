using PureEther.States.Interfaces;
using UnityEngine;

namespace PureEther.Player
{
	public class FirstPersonCamera : IUpdatable
	{
		private Transform m_playerTransform;
		private Transform m_cameraTransform;
		private float m_sensitivity;
		private float m_minVerticalAngle;
		private float m_maxVerticalAngle;
		private float m_yaw;
		private float m_pitch;

		public FirstPersonCamera(
			Transform playerTransform,
			Transform cameraTransform,
			float sensitivity = 2f,
			float minVerticalAngle = -85f,
			float maxVerticalAngle = 85f)
		{
			m_playerTransform = playerTransform;
			m_cameraTransform = cameraTransform;
			m_sensitivity = sensitivity;
			m_minVerticalAngle = minVerticalAngle;
			m_maxVerticalAngle = maxVerticalAngle;

			m_yaw = m_playerTransform.localEulerAngles.y;

			float startPitch = m_cameraTransform.localEulerAngles.x;
			m_pitch = startPitch > 180f ? startPitch - 360f : startPitch;
		}

		public void SetSensitivity(float sensitivity)
		{
			m_sensitivity = Mathf.Max(0.1f, sensitivity);
		}

		public void Update()
		{
			float mouseX = Input.GetAxis("Mouse X") * m_sensitivity;
			float mouseY = Input.GetAxis("Mouse Y") * m_sensitivity;

			m_yaw += mouseX;
			m_pitch -= mouseY;
			m_pitch = Mathf.Clamp(m_pitch, m_minVerticalAngle, m_maxVerticalAngle);

			m_playerTransform.localRotation = Quaternion.Euler(0f, m_yaw, 0f);
			m_cameraTransform.localRotation = Quaternion.Euler(m_pitch, 0f, 0f);
		}
	}
}