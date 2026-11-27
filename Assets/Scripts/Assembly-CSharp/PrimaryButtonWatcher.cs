using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class PrimaryButtonWatcher : MonoBehaviour
{
	public PrimaryButtonEvent primaryButtonPress;

	private bool lastButtonState;

	private List<InputDevice> devicesWithPrimaryButton;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void InputDevices_deviceConnected(InputDevice device)
	{
	}

	private void InputDevices_deviceDisconnected(InputDevice device)
	{
	}

	private void Update()
	{
	}
}
