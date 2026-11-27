using UnityEngine;
using UnityEngine.XR;

public class GorillaFireballControllerManager : MonoBehaviour
{
	public InputDevice leftHand;

	public InputDevice rightHand;

	public bool hasInitialized;

	public float leftHandLastState;

	public float rightHandLastState;

	public float throwingThreshold;

	private void Update()
	{
	}

	public void TryThrowFireball(bool isLeftHand)
	{
	}

	public void CreateFireball(bool isLeftHand)
	{
	}
}
