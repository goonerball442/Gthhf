using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Grab : MonoBehaviour
{
	public XRController RightHandController;

	public XRController LeftHandController;

	public float interactSphereRadius;

	public GameObject ObjectToGrab;

	public GameObject otherObjectToGrab;

	public GameObject otherObjectToGra;

	private Transform handTransform;

	private void Update()
	{
	}

	private void CheckInteraction(XRController handController)
	{
	}
}
