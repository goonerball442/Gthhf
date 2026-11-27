using System;
using UnityEngine;

public class LocalActivateOnDateRange : MonoBehaviour
{
	[Header("Activation Date and Time (UTC)")]
	public int activationYear;

	public int activationMonth;

	public int activationDay;

	public int activationHour;

	public int activationMinute;

	public int activationSecond;

	[Header("Deactivation Date and Time (UTC)")]
	public int deactivationYear;

	public int deactivationMonth;

	public int deactivationDay;

	public int deactivationHour;

	public int deactivationMinute;

	public int deactivationSecond;

	public GameObject[] gameObjectsToActivate;

	private bool isActive;

	private DateTime activationTime;

	private DateTime deactivationTime;

	public double dbgTimeUntilActivation;

	public double dbgTimeUntilDeactivation;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void InitActiveTimes()
	{
	}

	private void LateUpdate()
	{
	}
}
