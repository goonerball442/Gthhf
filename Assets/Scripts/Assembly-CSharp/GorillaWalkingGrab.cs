using UnityEngine;

public class GorillaWalkingGrab : MonoBehaviour
{
	public GameObject handToStickTo;

	public float ratioToUse;

	public float forceMultiplier;

	public int historySteps;

	public Rigidbody playspaceRigidbody;

	private Rigidbody thisRigidbody;

	private Vector3 lastPosition;

	private Vector3 maybeLastPositionIDK;

	private Vector3[] positionHistory;

	private int historyIndex;

	private void Start()
	{
	}

	private void FixedUpdate()
	{
	}

	private bool MakeJump()
	{
		return false;
	}

	private void OnCollisionStay(Collision collision)
	{
	}
}
