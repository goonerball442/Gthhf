using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Photon.Pun;
using Photon.Realtime;

public class SHOWNAMEANDSERVER : MonoBehaviourPunCallbacks
{
	[CompilerGenerated]
	private sealed class _003CSendWebhook_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string message;

		public string link;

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
		public _003CSendWebhook_003Ed__5(int _003C_003E1__state)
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

	public string webhookLink;

	private bool CanSend;

	public override void OnPlayerEnteredRoom(Player newPlayer)
	{
	}

	public override void OnPlayerLeftRoom(Player otherPlayer)
	{
	}

	private void Update()
	{
	}

	[IteratorStateMachine(typeof(_003CSendWebhook_003Ed__5))]
	private IEnumerator SendWebhook(string link, string message)
	{
		return null;
	}
}
