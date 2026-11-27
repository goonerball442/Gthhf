using UnityEngine;

public class ObjectChaser : MonoBehaviour
{
	public string targetTag;

	private bool isChasing;

	private float currentSpeed;

	private float maxSpeed;

	private float acceleration;

	private void Update()
	{
	}

	private void OnCollisionEnter(Collision collision)
	{
	}
}
