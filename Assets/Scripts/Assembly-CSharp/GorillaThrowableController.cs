using UnityEngine;
using UnityEngine.XR;

public class GorillaThrowableController : MonoBehaviour
{
	public Transform leftHandController;

	public Transform rightHandController;

	public bool leftHandIsGrabbing;

	public bool rightHandIsGrabbing;

	public GorillaThrowable leftHandGrabbedObject;

	public GorillaThrowable rightHandGrabbedObject;

	public float hoverVibrationStrength;

	public float hoverVibrationDuration;

	public float handRadius;

	private InputDevice rightDevice;

	private InputDevice leftDevice;

	private InputDevice inputDevice;

	private float triggerValue;

	private bool boolVar;

	private Collider[] colliders;

	private Collider minCollider;

	private Collider returnCollider;

	private float magnitude;

	public bool testCanGrab;

	private void Start()
	{
	}

	private void LateUpdate()
	{
	}

	private bool CheckIfHandHasReleased(XRNode node)
	{
		return false;
	}

	private bool CheckIfHandHasGrabbed(XRNode node)
	{
		return false;
	}

	private bool CanGrabAnObject(Transform handTransform, out Collider returnCollider)
	{
		returnCollider = null;
		return false;
	}

	public void GrabbableObjectHover(bool isLeft)
	{
	}
}
