using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class GorillaSlingshot : MonoBehaviour
{
	public Transform leftTop;

	public Transform rightTop;

	public Transform grabPoint;

	public LineRenderer lineRenderer;

	public GameObject projectilePrefab;

	private XRGrabInteractable grabInteractable;

	private Vector3 grabOffset;

	private bool isGrabbing;

	private void Start()
	{
	}

	private void OnGrab(XRBaseInteractor interactor)
	{
	}

	private void OnRelease(XRBaseInteractor interactor)
	{
	}

	private void Update()
	{
	}
}
