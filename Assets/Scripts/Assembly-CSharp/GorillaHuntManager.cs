using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Photon.Pun;
using Photon.Realtime;

public class GorillaHuntManager : GorillaGameManager, IInRoomCallbacks, IMatchmakingCallbacks, IPunObservable
{
	[CompilerGenerated]
	private sealed class _003CStartHuntCountdown_003Ed__25 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GorillaHuntManager _003C_003E4__this;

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
		public _003CStartHuntCountdown_003Ed__25(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CHuntEnd_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GorillaHuntManager _003C_003E4__this;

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
		public _003CHuntEnd_003Ed__28(int _003C_003E1__state)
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

	public float tagDistanceThreshold;

	public float tagCoolDown;

	public int[] currentHuntedArray;

	public List<Player> currentHunted;

	public int[] currentTargetArray;

	public List<Player> currentTarget;

	public bool huntStarted;

	public bool waitingToStartNextHuntGame;

	public bool inStartCountdown;

	public int countDownTime;

	public double timeHuntGameEnded;

	public float timeLastSlowTagged;

	public object objRef;

	private int iterator1;

	private Player tempRandPlayer;

	private int tempRandIndex;

	private int notHuntedCount;

	private int tempTargetIndex;

	private Player tempPlayer;

	private int copyListToArrayIndex;

	private int copyArrayToListIndex;

	public override string GameMode()
	{
		return null;
	}

	public override void Awake()
	{
	}

	public void UpdateState()
	{
	}

	public void CleanUpHunt()
	{
	}

	[IteratorStateMachine(typeof(_003CStartHuntCountdown_003Ed__25))]
	public IEnumerator StartHuntCountdown()
	{
		return null;
	}

	public void StartHunt()
	{
	}

	public void RandomizePlayerList(ref List<Player> listToRandomize)
	{
	}

	[IteratorStateMachine(typeof(_003CHuntEnd_003Ed__28))]
	public IEnumerator HuntEnd()
	{
		return null;
	}

	public void UpdateHuntState()
	{
	}

	private void EndHuntGame()
	{
	}

	public override bool LocalCanTag(Player myPlayer, Player otherPlayer)
	{
		return false;
	}

	public override void ReportTag(Player taggedPlayer, Player taggingPlayer)
	{
	}

	public bool IsTargetOf(Player huntingPlayer, Player huntedPlayer)
	{
		return false;
	}

	public Player GetTargetOf(Player player)
	{
		return null;
	}

	public override void OnPlayerEnteredRoom(Player newPlayer)
	{
	}

	[PunRPC]
	public override void NewVRRig(Player player, int vrrigPhotonViewID, bool didntDoTutorial)
	{
	}

	public override void OnPlayerLeftRoom(Player otherPlayer)
	{
	}

	private void CopyHuntDataListToArray()
	{
	}

	private void CopyHuntDataArrayToList()
	{
	}

	private void Photon_002ERealtime_002EIInRoomCallbacks_002EOnMasterClientSwitched(Player newMasterClient)
	{
	}

	public void CopyRoomDataToLocalData()
	{
	}

	[PunRPC]
	public override void ReportTagRPC(Player taggedPlayer, PhotonMessageInfo info)
	{
	}

	private void Photon_002EPun_002EIPunObservable_002EOnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
	}

	public override int MyMatIndex(Player forPlayer)
	{
		return 0;
	}

	public override float[] LocalPlayerSpeed()
	{
		return null;
	}
}
