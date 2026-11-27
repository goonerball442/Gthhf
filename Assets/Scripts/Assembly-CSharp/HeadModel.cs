using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class HeadModel : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDisableAfterASecond_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HeadModel _003C_003E4__this;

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
		public _003CDisableAfterASecond_003Ed__6(int _003C_003E1__state)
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

	public GameObject[] cosmetics;

	private GameObject objRef;

	private List<GameObject> currentActiveObjects;

	private Dictionary<string, GameObject> cosmeticDict;

	private bool initialized;

	public void Awake()
	{
	}

	[IteratorStateMachine(typeof(_003CDisableAfterASecond_003Ed__6))]
	private IEnumerator DisableAfterASecond()
	{
		return null;
	}

	public void OnEnable()
	{
	}

	public void SetCosmeticActive(string activeCosmeticName)
	{
	}

	public void SetCosmeticActiveArray(string[] activeCosmeticNames)
	{
	}

	private void SetChildRenderers(GameObject obj, bool setEnabled)
	{
	}
}
