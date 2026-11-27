using UnityEngine;

public class FovChange : MonoBehaviour
{
	public Camera Front;

	public Camera Back;

	private float minValue;

	private float maxValue;

	private float changeAmount;

	public TextMesh Fovtext;

	public bool isfovup;

	private void OnTriggerEnter(Collider other)
	{
	}
}
