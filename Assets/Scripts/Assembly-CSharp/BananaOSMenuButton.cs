using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BananaOSMenuButton : GorillaPressableButton
{
	[CompilerGenerated]
	private sealed class _003CButtonColorUpdate_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BananaOSMenuButton _003C_003E4__this;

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
		public _003CButtonColorUpdate_003Ed__4(int _003C_003E1__state)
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

	public List<GameObject> ObjectsToDisable;

	public List<GameObject> ObjectsToEnable;

	public float buttonFadeTime;

	public override void ButtonActivation()
	{
	}

	[IteratorStateMachine(typeof(_003CButtonColorUpdate_003Ed__4))]
	private IEnumerator ButtonColorUpdate()
	{
		return null;
	}
}
