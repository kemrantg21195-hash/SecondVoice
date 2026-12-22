using System;
using UnityEngine;

namespace PureEther.Player
{
	public class PlayerMovementModel
	{
		public float WalkSpeed { get; }
		public float SprintSpeed { get; }
		public float JumpHeight { get; }
		public float Gravity { get; }
		public float Sensitivity { get; set; }
		public float MinPitch { get; }
		public float MaxPitch { get; }

		public float WalkBobFrequency { get; }
		public float WalkBobAmplitude { get; }
		public float SprintBobFrequency { get; }
		public float SprintBobAmplitude { get; }
		public float BobReturnSpeed { get; }

		public float Yaw { get; private set; }
		public float Pitch { get; private set; }
		public float VerticalVelocity { get; set; }
		public bool IsGrounded { get; set; }
		public Vector3 CameraBobOffset { get; private set; }

		public event Action<Vector3> OnMoveRequested;
		public event Action<float, float> OnRotationChanged;
		public event Action<Vector3> OnCameraBobChanged;

		public PlayerMovementModel(
			float walkSpeed = 5f,
			float sprintSpeed = 8.5f,
			float jumpHeight = 1.4f,
			float gravity = -19.62f,
			float sensitivity = 0.2f,
			float minPitch = -85f,
			float maxPitch = 85f,
			float walkBobFrequency = 10f,
			float walkBobAmplitude = 0.04f,
			float sprintBobFrequency = 14f,
			float sprintBobAmplitude = 0.08f,
			float bobReturnSpeed = 8f)
		{
			WalkSpeed = walkSpeed;
			SprintSpeed = sprintSpeed;
			JumpHeight = jumpHeight;
			Gravity = gravity;
			Sensitivity = sensitivity;
			MinPitch = minPitch;
			MaxPitch = maxPitch;

			WalkBobFrequency = walkBobFrequency;
			WalkBobAmplitude = walkBobAmplitude;
			SprintBobFrequency = sprintBobFrequency;
			SprintBobAmplitude = sprintBobAmplitude;
			BobReturnSpeed = bobReturnSpeed;
		}

		public void SetRotation(float yaw, float pitch)
		{
			Yaw = yaw;
			Pitch = Mathf.Clamp(pitch, MinPitch, MaxPitch);
			OnRotationChanged?.Invoke(Yaw, Pitch);
		}

		public void RequestMove(Vector3 motion)
		{
			OnMoveRequested?.Invoke(motion);
		}

		public void SetCameraBobOffset(Vector3 offset)
		{
			CameraBobOffset = offset;
			OnCameraBobChanged?.Invoke(CameraBobOffset);
		}
	}
}