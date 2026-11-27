using UnityEngine;

public class CalibrationCube : MonoBehaviour
{
	public PrimaryButtonWatcher watcher;

	public GameObject rightController;

	public GameObject leftController;

	public GameObject playerBody;

	private float calibratedLength;

	private float lastCalibratedLength;

	public float minLength;

	public float maxLength;

	public float baseLength;

	private void Start()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
	}

	private void OnTriggerExit(Collider other)
	{
	}

	public void RecalibrateSize(bool pressed)
	{
	}
}
