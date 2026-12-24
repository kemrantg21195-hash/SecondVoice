using UnityEngine;

namespace Movement
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovementView : MonoBehaviour
    {
        [SerializeField] private CharacterController m_characterController;

        public bool IsGrounded => m_characterController.isGrounded;
        public Vector3 Forward => transform.forward;
        public Vector3 Right => transform.right;
        public float Yaw => transform.eulerAngles.y;

        private void Awake()
        {
            if (m_characterController == null)
            {
                m_characterController = GetComponent<CharacterController>();
            }
        }

        public void Move(Vector3 movement)
        {
            m_characterController.Move(movement);
        }

        public void SetYaw(float yaw)
        {
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }
    }
}