using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

public class CheckDownMessage : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CCheckDownMessageCoroutine_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CheckDownMessage _003C_003E4__this;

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
		public _003CCheckDownMessageCoroutine_003Ed__2(int _003C_003E1__state)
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

	public AudioSource audioSource;

	private void Start()
	{
	}

	[IteratorStateMachine(typeof(_003CCheckDownMessageCoroutine_003Ed__2))]
	private IEnumerator CheckDownMessageCoroutine()
	{
		return null;
	}

	private void OnGetTitleDataSuccess(GetTitleDataResult result)
	{
	}

	private void OnGetTitleDataError(PlayFabError error)
	{
	}
}
