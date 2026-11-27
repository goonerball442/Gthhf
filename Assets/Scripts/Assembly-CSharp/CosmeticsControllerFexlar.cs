using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Photon.Pun;
using UnityEngine;
using UnityEngine.XR;

public class CosmeticsControllerFexlar : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CHapticPulses_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public bool forLeftController;

		public float amplitude;

		public CosmeticsControllerFexlar _003C_003E4__this;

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
		public _003CHapticPulses_003Ed__9(int _003C_003E1__state)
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

	public bool enableButton;

	public string CosmeticName;

	private float hapticWaitSeconds;

	public NetworkPlayerSpawner networkSpawner;

	private PhotonView photonView;

	private void Update()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
	}

	private void OnTriggerExit(Collider other)
	{
	}

	public void StartVibration(bool forLeftController, float amplitude, float duration)
	{
	}

	[IteratorStateMachine(typeof(_003CHapticPulses_003Ed__9))]
	private IEnumerator HapticPulses(bool forLeftController, float amplitude, float duration)
	{
		return null;
	}
}
