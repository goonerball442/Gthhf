using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ChestHeartbeat : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CHeartBeat_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ChestHeartbeat _003C_003E4__this;

		private float _003CstartTime_003E5__2;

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
		public _003CHeartBeat_003Ed__13(int _003C_003E1__state)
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

	public int millisToWait;

	public int millisMin;

	public int lastShot;

	public AudioSource audioSource;

	public Transform scaleTransform;

	private float deltaTime;

	private float heartMinSize;

	private float heartMaxSize;

	private float minTime;

	private float maxTime;

	private float endtime;

	private float currentTime;

	public void Update()
	{
	}

	[IteratorStateMachine(typeof(_003CHeartBeat_003Ed__13))]
	private IEnumerator HeartBeat()
	{
		return null;
	}
}
