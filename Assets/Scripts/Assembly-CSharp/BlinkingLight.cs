using UnityEngine;

public class BlinkingLight : MonoBehaviour
{
	public Material[] materialArray;

	public float minTime;

	public float maxTime;

	private float nextChange;

	private MeshRenderer meshRenderer;

	private void Awake()
	{
	}

	private void Update()
	{
	}
}
