using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Karmasmodmenubutton : GorillaPressableButton
{
	[Serializable]
	public class ToggledObject
	{
		public GameObject gameObject;

		public Material originalMaterial;

		public Material toggledMaterial;
	}

	[CompilerGenerated]
	private sealed class _003CButtonColorUpdate_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Karmasmodmenubutton _003C_003E4__this;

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
		public _003CButtonColorUpdate_003Ed__6(int _003C_003E1__state)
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

	public List<ToggledObject> ObjectsToToggle;

	public float buttonFadeTime;

	private bool wasButtonToggled;

	private bool isButtonToggled;

	public override void ButtonActivation()
	{
	}

	[IteratorStateMachine(typeof(_003CButtonColorUpdate_003Ed__6))]
	private IEnumerator ButtonColorUpdate()
	{
		return null;
	}
}
