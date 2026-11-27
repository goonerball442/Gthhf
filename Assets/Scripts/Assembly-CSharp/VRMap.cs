using System;
using UnityEngine;
using UnityEngine.XR;

[Serializable]
public class VRMap
{
	public XRNode vrTargetNode;

	public Transform overrideTarget;

	public Transform rigTarget;

	public Vector3 trackingPositionOffset;

	public Vector3 trackingRotationOffset;

	public Transform headTransform;

	public Vector3 syncPos;

	public Quaternion syncRotation;

	public float calcT;

	public void MapOther(float lerpValue)
	{
	}

	public void MapMine(float ratio, Transform playerOffsetTransform)
	{
	}

	public virtual void MapOtherFinger(float handSync, float lerpValue)
	{
	}

	public virtual void MapMyFinger(float lerpValue)
	{
	}

	public virtual void LerpFinger(float lerpValue)
	{
	}
}
