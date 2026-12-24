using UnityEngine;

namespace PlayerCamera
{
    public class PlayerCameraView : MonoBehaviour
    {
        [SerializeField] private UnityEngine.Camera m_camera;

        public Vector3 DefaultLocalPosition => m_defaultLocalPosition;
        public Vector3 CurrentLocalPosition => transform.localPosition;

        private Vector3 m_defaultLocalPosition;

        private void Awake()
        {
            if (m_camera == null)
            {
                m_camera = GetComponent<UnityEngine.Camera>();
            }

            m_defaultLocalPosition = transform.localPosition;
        }

        public Ray GetCenterRay()
        {
            return m_camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        }

        public void SetPitch(float pitch)
        {
            transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        public void SetLocalPosition(Vector3 localPosition)
        {
            transform.localPosition = localPosition;
        }
    }
}