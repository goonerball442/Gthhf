using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class GorillaNot : MonoBehaviourPunCallbacks
{
	private class RPCCallTracker
	{
		public int RPCCalls;

		public int RPCCallsMax;
	}

	[CompilerGenerated]
	private sealed class _003CCheckReports_003Ed__44 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GorillaNot _003C_003E4__this;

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
		public _003CCheckReports_003Ed__44(int _003C_003E1__state)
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
	private sealed class _003CQuitDelay_003Ed__51 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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
		public _003CQuitDelay_003Ed__51(int _003C_003E1__state)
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

	public static GorillaNot instance;

	private bool _sendReport;

	private string _suspiciousPlayerId;

	private string _suspiciousPlayerName;

	private string _suspiciousReason;

	internal List<string> reportedPlayers;

	public byte roomSize;

	public float lastCheck;

	public float checkCooldown;

	public float userDecayTime;

	public Player currentMasterClient;

	public bool testAssault;

	private const byte ReportAssault = 8;

	private int lowestActorNumber;

	private int calls;

	public int rpcCallLimit;

	public int logErrorMax;

	public int rpcErrorMax;

	private object outObj;

	private Player tempPlayer;

	private int logErrorCount;

	private int stringIndex;

	private string playerID;

	private string playerNick;

	private int lastServerTimestamp;

	private const string InvalidRPC = "invalid RPC stuff";

	private Dictionary<string, Dictionary<string, RPCCallTracker>> userRPCCalls;

	private ExitGames.Client.Photon.Hashtable hashTable;

	private bool sendReport
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	private string suspiciousPlayerId
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private string suspiciousPlayerName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private string suspiciousReason
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private void Start()
	{
	}

	public void LogErrorCount(string logString, string stackTrace, LogType type)
	{
	}

	public void SendReport(string susReason, string susId, string susNick)
	{
	}

	[IteratorStateMachine(typeof(_003CCheckReports_003Ed__44))]
	private IEnumerator CheckReports()
	{
		return null;
	}

	private int LowestActorNumber()
	{
		return 0;
	}

	public override void OnPlayerLeftRoom(Player otherPlayer)
	{
	}

	public static void IncrementRPCCall(PhotonMessageInfo info, [CallerMemberName] string callingMethod = "")
	{
	}

	private void IncrementRPCCallLocal(PhotonMessageInfo info, string rpcFunction)
	{
	}

	private bool IncrementRPCTracker(in Player sender, in string rpcFunction, in int callLimit)
	{
		return false;
	}

	private RPCCallTracker GetRPCCallTracker(in Player sender, in string rpcFunction)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CQuitDelay_003Ed__51))]
	private IEnumerator QuitDelay()
	{
		return null;
	}

	private void SetToRoomCreatorIfHere()
	{
	}

	private bool ShouldDisconnectFromRoom()
	{
		return false;
	}

	private void CloseInvalidRoom()
	{
	}
}
