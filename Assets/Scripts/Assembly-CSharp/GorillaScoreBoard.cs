using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI;

public class GorillaScoreBoard : MonoBehaviourPunCallbacks, IInRoomCallbacks, IOnEventCallback
{
	[CompilerGenerated]
	private sealed class _003CRefreshData_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GorillaScoreBoard _003C_003E4__this;

		public int actorNumber1;

		public int actorNumber2;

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
		public _003CRefreshData_003Ed__18(int _003C_003E1__state)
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

	public GameObject scoreBoardLinePrefab;

	public int startingYValue;

	public int lineHeight;

	public GorillaGameManager gameManager;

	public string gameType;

	public bool includeMMR;

	public bool isActive;

	public List<GorillaPlayerScoreboardLine> lines;

	public Text boardText;

	public Text buttonText;

	private int i;

	public void Awake()
	{
	}

	public string GetBeginningString()
	{
		return null;
	}

	public void Update()
	{
	}

	public override void OnPlayerLeftRoom(Player otherPlayer)
	{
	}

	public void RedrawPlayerLines()
	{
	}

	public Player FindPlayerforVRRig(VRRig vRRig)
	{
		return null;
	}

	private void Photon_002ERealtime_002EIOnEventCallback_002EOnEvent(EventData photonEvent)
	{
	}

	[IteratorStateMachine(typeof(_003CRefreshData_003Ed__18))]
	public IEnumerator RefreshData(int actorNumber1, int actorNumber2)
	{
		return null;
	}

	private int GetActorIDFromUserID(string userID)
	{
		return 0;
	}

	public string NormalizeName(bool doIt, string text)
	{
		return null;
	}
}
