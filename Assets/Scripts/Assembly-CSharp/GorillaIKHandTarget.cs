using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class GorillaIKHandTarget : MonoBehaviour
{
	public GameObject handToStickTo;

	public bool isLeftHand;

	public float hapticStrength;

	private Rigidbody thisRigidbody;

	private XRController controllerReference;

	private void Start()
	{
	}

	private void FixedUpdate()
	{
	}

	private void OnCollisionEnter(Collision collision)
	{
	}
}
