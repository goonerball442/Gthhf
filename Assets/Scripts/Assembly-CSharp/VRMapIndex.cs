using System;
using UnityEngine;
using UnityEngine.XR;

[Serializable]
public class VRMapIndex : VRMap
{
	public InputFeatureUsage inputAxis;

	public float triggerTouch;

	public float triggerValue;

	public Transform fingerBone1;

	public Transform fingerBone2;

	public Transform fingerBone3;

	public float closedAngles;

	public Vector3 closedAngle1;

	public Vector3 closedAngle2;

	public Vector3 closedAngle3;

	public Vector3 startingAngle1;

	public Vector3 startingAngle2;

	public Vector3 startingAngle3;

	private InputDevice myInputDevice;

	public override void MapMyFinger(float lerpValue)
	{
	}

	public override void LerpFinger(float lerpValue)
	{
	}
}
