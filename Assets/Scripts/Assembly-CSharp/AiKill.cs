using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class AiKill : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CTeleportPlayer_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AiKill _003C_003E4__this;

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
		public _003CTeleportPlayer_003Ed__9(int _003C_003E1__state)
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

	public Transform gorillaPlayer;

	public Transform respawnPoint;

	public List<GameObject> mapsToDisable;

	public float delayBeforeReEnabling;

	public float timeBeforeTeleport;

	public GameObject jumpscareObject;

	public float jumpscareDuration;

	public bool isJumpscaring;

	private void OnTriggerEnter(Collider other)
	{
	}

	[IteratorStateMachine(typeof(_003CTeleportPlayer_003Ed__9))]
	private IEnumerator TeleportPlayer()
	{
		return null;
	}

	private void DisableJumpscare()
	{
	}
}
