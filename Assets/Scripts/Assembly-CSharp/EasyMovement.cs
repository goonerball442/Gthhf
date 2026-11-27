using UnityEngine;
using easyInputs;

public class EasyMovement : MonoBehaviour
{
	[Header("Options")]
	public bool AllowJumping;

	public bool AllowSprinting;

	public float WalkSpeed;

	public float SprintSpeed;

	public float JumpForce;

	[Header("Hand")]
	public EasyHand Hand;

	[Header("Head")]
	public Transform Head;

	[Header("Height")]
	public float MinHeight;

	public float MaxHeight;

	[Header("Character Controller")]
	public CharacterController controller;

	private Vector2 ThumbStick2DAxis;

	private float originalStepOffset;

	private Quaternion HeadRotation;

	private bool IsSprinting;

	private float Gravity;

	private Vector3 velocity;

	private void Update()
	{
	}

	private void MovePlayer()
	{
	}

	private void CharacterController()
	{
	}
}
