using SO;
using UnityEngine;

namespace Movement
{
    public class PlayerMovementModel
    {
        public bool IsMoving => m_isMoving;
        public bool IsSprinting => m_isSprinting;

        private readonly PlayerConfig m_playerConfig;

        private float m_verticalVelocity;
        private bool m_isMoving;
        private bool m_isSprinting;

        public PlayerMovementModel(PlayerConfig playerConfig)
        {
            m_playerConfig = playerConfig;
        }

        public Vector3 GetMovement(
            Vector2 input,
            Vector3 forward,
            Vector3 right,
            bool isGrounded,
            bool isSprintPressed,
            bool isJumpPressed,
            float deltaTime)
        {
            m_isMoving = input.sqrMagnitude > 0.01f;
            m_isSprinting = m_isMoving && isSprintPressed;

            if (isGrounded && m_verticalVelocity < 0f)
            {
                m_verticalVelocity = -2f;
            }

            if (isGrounded && isJumpPressed)
            {
                m_verticalVelocity = Mathf.Sqrt(m_playerConfig.JumpHeight * -2f * m_playerConfig.Gravity);
            }

            m_verticalVelocity += m_playerConfig.Gravity * deltaTime;

            float speed = m_isSprinting ? m_playerConfig.SprintSpeed : m_playerConfig.WalkSpeed;
            Vector3 direction = (forward * input.y + right * input.x).normalized;
            Vector3 velocity = direction * speed + Vector3.up * m_verticalVelocity;

            return velocity * deltaTime;
        }
    }
}