using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BetterTeleportV2 : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CEnableCollidersAfterDelay_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BetterTeleportV2 _003C_003E4__this;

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
		public _003CEnableCollidersAfterDelay_003Ed__5(int _003C_003E1__state)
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

	[Header("This script was made by LeXLeo119 Edited by RG_vr. Do not claim it as your own.")]
	public GameObject GorillaPlayer;

	public GameObject TeleportTo;

	public Collider[] CollidersToDisable;

	public float DisableTime;

	public void OnTriggerEnter(Collider other)
	{
	}

	[IteratorStateMachine(typeof(_003CEnableCollidersAfterDelay_003Ed__5))]
	private IEnumerator EnableCollidersAfterDelay()
	{
		return null;
	}
}
