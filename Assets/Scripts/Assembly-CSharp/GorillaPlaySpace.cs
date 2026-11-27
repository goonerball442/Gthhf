using UnityEngine;

public class GorillaPlaySpace : MonoBehaviour
{
	private static GorillaPlaySpace _instance;

	public Collider headCollider;

	public Collider bodyCollider;

	public Transform rightHandTransform;

	public Transform leftHandTransform;

	public Vector3 headColliderOffset;

	public Vector3 bodyColliderOffset;

	private Vector3 lastLeftHandPosition;

	private Vector3 lastRightHandPosition;

	private Vector3 lastLeftHandPositionForTag;

	private Vector3 lastRightHandPositionForTag;

	private Vector3 lastBodyPositionForTag;

	private Vector3 lastHeadPositionForTag;

	private Rigidbody playspaceRigidbody;

	public Transform headsetTransform;

	public Vector3 rightHandOffset;

	public Vector3 leftHandOffset;

	public VRRig vrRig;

	public VRRig offlineVRRig;

	public float vibrationCooldown;

	public float vibrationDuration;

	private float leftLastTouchedSurface;

	private float rightLastTouchedSurface;

	public VRRig myVRRig;

	private float bodyHeight;

	public float tagCooldown;

	public float taggedTime;

	public float disconnectTime;

	public float maxStepVelocity;

	public float hapticWaitSeconds;

	public float tapHapticDuration;

	public float tapHapticStrength;

	public float tagHapticDuration;

	public float tagHapticStrength;

	public float taggedHapticDuration;

	public float taggedHapticStrength;

	public static GorillaPlaySpace Instance => null;

	private void Awake()
	{
	}
}
