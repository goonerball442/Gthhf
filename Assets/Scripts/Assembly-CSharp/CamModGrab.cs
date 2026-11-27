using UnityEngine;

public class CamModGrab : MonoBehaviour
{
	[Header("Give Cred To Smexy Noobie")]
	public Collider LeftHand;

	public Collider RightHand;

	public GameObject Grabbable;

	private bool _isGrabbing;

	private Transform _originalParent;

	private void Start()
	{
	}

	private void Update()
	{
	}
}
