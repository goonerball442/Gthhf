using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Networking;

public class LobbyTracker : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CSendDiscordNotification_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string message;

		public LobbyTracker _003C_003E4__this;

		private UnityWebRequest _003Cwww_003E5__2;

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
		public _003CSendDiscordNotification_003Ed__3(int _003C_003E1__state)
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

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	public string webhookUrl;

	public void PlayerJoinedLobby(string playerName, string lobbyName)
	{
	}

	public void PlayerLeftLobby(string playerName, string lobbyName)
	{
	}

	[IteratorStateMachine(typeof(_003CSendDiscordNotification_003Ed__3))]
	private IEnumerator SendDiscordNotification(string message)
	{
		return null;
	}
}
