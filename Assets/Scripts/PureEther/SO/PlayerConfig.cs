using UnityEngine;

namespace SO
{
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "SO/PlayerConfig")]
    public class PlayerConfig : ScriptableObject
    {
        [Header("Movement")]
        [Range(0f, 30f)]
        public float WalkSpeed = 5f;

        [Range(0f, 40f)]
        public float SprintSpeed = 8.5f;

        [Range(0f, 10f)]
        public float JumpHeight = 1.5f;

        [Range(-50f, -1f)]
        public float Gravity = -19.62f;

        [Header("Camera")]
        [Range(0.01f, 2f)]
        public float MouseSensitivity = 0.2f;

        [Range(-90f, 0f)]
        public float MinVerticalAngle = -80f;

        [Range(0f, 90f)]
        public float MaxVerticalAngle = 80f;

        [Header("Head Bob")]
        [Range(0f, 25f)]
        public float WalkBobFrequency = 10f;

        [Range(0f, 0.5f)]
        public float WalkBobAmplitude = 0.04f;

        [Range(0f, 30f)]
        public float SprintBobFrequency = 15f;

        [Range(0f, 0.5f)]
        public float SprintBobAmplitude = 0.08f;

        [Range(1f, 20f)]
        public float BobResetSpeed = 8f;
    }
}