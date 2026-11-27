using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.XR;

public class GorillaTagger : MonoBehaviour
{
	public enum StatusEffect
	{
		None = 0,
		Frozen = 1,
		Slowed = 2,
		Dead = 3,
		Infected = 4,
		It = 5
	}

	[CompilerGenerated]
	private sealed class _003CHapticPulses_003Ed__68 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public bool forLeftController;

		public float amplitude;

		public GorillaTagger _003C_003E4__this;

		public float duration;

		private float _003CstartTime_003E5__2;

		private uint _003Cchannel_003E5__3;

		private InputDevice _003Cdevice_003E5__4;

		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CHapticPulses_003Ed__68(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	private static GorillaTagger _instance;

	public float sphereCastRadius;

	public bool inCosmeticsRoom;

	public SphereCollider headCollider;

	public CapsuleCollider bodyCollider;

	private Vector3 lastLeftHandPositionForTag;

	private Vector3 lastRightHandPositionForTag;

	private Vector3 lastBodyPositionForTag;

	private Vector3 lastHeadPositionForTag;

	public Transform rightHandTransform;

	public Transform leftHandTransform;

	public float hapticWaitSeconds;

	public float handTapVolume;

	public float tapCoolDown;

	public float lastLeftTap;

	public float lastRightTap;

	public float tapHapticDuration;

	public float tapHapticStrength;

	public float tagHapticDuration;

	public float tagHapticStrength;

	public float taggedHapticDuration;

	public float taggedHapticStrength;

	private bool leftHandTouching;

	private bool rightHandTouching;

	public float taggedTime;

	public float tagCooldown;

	public float slowCooldown;

	public VRRig myVRRig;

	public VRRig offlineVRRig;

	public GameObject mainCamera;

	public bool testTutorial;

	public bool disableTutorial;

	public bool frameRateUpdated;

	public GameObject leftHandTriggerCollider;

	public GameObject rightHandTriggerCollider;

	public Camera mirrorCamera;

	private Vector3 leftRaycastSweep;

	private Vector3 leftHeadRaycastSweep;

	private Vector3 rightRaycastSweep;

	private Vector3 rightHeadRaycastSweep;

	private Vector3 headRaycastSweep;

	private Vector3 bodyRaycastSweep;

	private InputDevice rightDevice;

	private InputDevice leftDevice;

	private bool primaryButtonPressRight;

	private bool secondaryButtonPressRight;

	private bool primaryButtonPressLeft;

	private bool secondaryButtonPressLeft;

	private RaycastHit hitInfo;

	public Player otherPlayer;

	private Player tryPlayer;

	private Vector3 topVector;

	private Vector3 bottomVector;

	private Vector3 bodyVector;

	private int tempInt;

	private InputDevice inputDevice;

	private bool wasInOverlay;

	public StatusEffect currentStatus;

	public float statusStartTime;

	public float statusEndTime;

	public static GorillaTagger Instance => null;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void LateUpdate()
	{
	}

	public bool TryToTag(RaycastHit hitInfo, bool isBodyTag, out Player taggedPlayer)
	{
		taggedPlayer = null;
		return false;
	}

	public void StartVibration(bool forLeftController, float amplitude, float duration)
	{
	}

	[IteratorStateMachine(typeof(_003CHapticPulses_003Ed__68))]
	private IEnumerator HapticPulses(bool forLeftController, float amplitude, float duration)
	{
		return null;
	}

	public void UpdateColor(float red, float green, float blue)
	{
	}

	private void OnTriggerEnter(Collider other)
	{
	}

	public void ShowCosmeticParticles(bool showParticles)
	{
	}

	public void ApplyStatusEffect(StatusEffect newStatus, float duration)
	{
	}

	public void CheckEndStatusEffect()
	{
	}

	public void EndStatusEffect(StatusEffect effectToEnd)
	{
	}
}
