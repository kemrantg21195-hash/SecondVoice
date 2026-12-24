using SO;
using UnityEngine;

namespace PlayerCamera
{
    public class PlayerCameraModel
    {
        public float Yaw => m_yaw;
        public float Pitch => m_pitch;

        private readonly PlayerConfig m_playerConfig;

        private float m_yaw;
        private float m_pitch;
        private float m_bobTimer;

        public PlayerCameraModel(PlayerConfig playerConfig)
        {
            m_playerConfig = playerConfig;
        }

        public void SetInitialYaw(float yaw)
        {
            m_yaw = yaw;
        }

        public void UpdateRotation(Vector2 lookInput)
        {
            m_yaw += lookInput.x * m_playerConfig.MouseSensitivity;
            m_pitch -= lookInput.y * m_playerConfig.MouseSensitivity;
            m_pitch = Mathf.Clamp(m_pitch, m_playerConfig.MinVerticalAngle, m_playerConfig.MaxVerticalAngle);
        }

        public Vector3 GetHeadBobPosition(
            Vector3 defaultLocalPosition,
            Vector3 currentLocalPosition,
            bool isMoving,
            bool isSprinting,
            bool isGrounded,
            float deltaTime)
        {
            if (isGrounded && isMoving)
            {
                float frequency = isSprinting ? m_playerConfig.SprintBobFrequency : m_playerConfig.WalkBobFrequency;
                float amplitude = isSprinting ? m_playerConfig.SprintBobAmplitude : m_playerConfig.WalkBobAmplitude;

                m_bobTimer += deltaTime * frequency;

                float targetY = defaultLocalPosition.y + Mathf.Sin(m_bobTimer) * amplitude;
                return new Vector3(defaultLocalPosition.x, targetY, defaultLocalPosition.z);
            }

            m_bobTimer = 0f;
            return Vector3.Lerp(currentLocalPosition, defaultLocalPosition, deltaTime * m_playerConfig.BobResetSpeed);
        }
    }
}