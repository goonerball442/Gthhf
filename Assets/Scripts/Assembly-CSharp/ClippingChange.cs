using UnityEngine;

public class ClippingChange : MonoBehaviour
{
	public Camera Front;

	public Camera Back;

	public TextMesh Cliptext;

	public bool isfovup;

	private float minClipValue;

	private float maxClipValue;

	private float clipChangeAmount;

	private string button;

	private void Start()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
	}
}
