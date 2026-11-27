using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.Networking;

namespace GorillaNetworking
{
	public class PhotonNetworkController : MonoBehaviourPunCallbacks
	{
		public enum ConnectionState
		{
			Initialization = 0,
			WrongVersion = 1,
			DeterminingPingsAndPlayerCount = 2,
			ConnectedAndWaiting = 3,
			DisconnectingFromRoom = 4,
			JoiningPublicRoom = 5,
			JoiningSpecificRoom = 6,
			JoiningFriend = 7,
			InPrivateRoom = 8,
			InPublicRoom = 9
		}

		public enum ConnectionEvent
		{
			InitialConnection = 0,
			OnConnectedToMaster = 1,
			AttemptJoinPublicRoom = 2,
			AttemptJoinSpecificRoom = 3,
			AttemptToCreateRoom = 4,
			Disconnect = 5,
			OnJoinedRoom = 6,
			OnJoinRoomFailed = 7,
			OnJoinRandomFailed = 8,
			OnCreateRoomFailed = 9,
			OnDisconnected = 10,
			FoundFriendToJoin = 11,
			FollowFriendToPub = 12
		}

		[CompilerGenerated]
		private sealed class _003CDisableOnStart_003Ed__51 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PhotonNetworkController _003C_003E4__this;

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
			public _003CDisableOnStart_003Ed__51(int _003C_003E1__state)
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
		private sealed class _003CSearchForFriendToJoin_003Ed__88 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public string userID;

			public PhotonNetworkController _003C_003E4__this;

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
			public _003CSearchForFriendToJoin_003Ed__88(int _003C_003E1__state)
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
		private sealed class _003CUpdatePlayerCount_003Ed__92 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PhotonNetworkController _003C_003E4__this;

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
			public _003CUpdatePlayerCount_003Ed__92(int _003C_003E1__state)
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

		public static PhotonNetworkController instance;

		public int incrementCounter;

		private ConnectionState currentState;

		public PlayFabAuthenticator playFabAuthenticator;

		public string[] serverRegions;

		public string gameVersion;

		public bool isPrivate;

		public string customRoomID;

		public GameObject playerOffset;

		public SkinnedMeshRenderer[] offlineVRRig;

		public bool attemptingToConnect;

		private int currentRegionIndex;

		public string currentGameType;

		public bool wrongVersion;

		public bool roomCosmeticsInitialized;

		public GameObject photonVoiceObjectPrefab;

		public Dictionary<string, bool> playerCosmeticsLookup;

		private bool pastFirstConnection;

		public float defaultLimit;

		public float defaultMultiplier;

		private float lastHeadRightHandDistance;

		private float lastHeadLeftHandDistance;

		private float pauseTime;

		private float disconnectTime;

		public bool disableAFKKick;

		private float headRightHandDistance;

		private float headLeftHandDistance;

		private Quaternion headQuat;

		private Quaternion lastHeadQuat;

		public GameObject[] disableOnStartup;

		public GameObject[] enableOnStartup;

		private string roomCharacters;

		public bool updatedName;

		private int[] playersInRegion;

		private int[] pingInRegion;

		public List<string> friendIDList;

		private bool successfullyFoundFriend;

		private float startingToLookForFriend;

		private float timeToSpendLookingForFriend;

		private bool joiningWithFriend;

		private string friendToFollow;

		private bool isRoomFull;

		private bool doesRoomExist;

		private bool createRoom;

		public GorillaNetworkJoinTrigger privateTrigger;

		public GorillaNetworkJoinTrigger currentJoinTrigger;

		public void InitiateConnection()
		{
		}

		public void Awake()
		{
		}

		public void Start()
		{
		}

		[IteratorStateMachine(typeof(_003CDisableOnStart_003Ed__51))]
		private IEnumerator DisableOnStart()
		{
			return null;
		}

		public void FixedUpdate()
		{
		}

		private void ProcessInitializationState(ConnectionEvent connectionEvent)
		{
		}

		private void ProcessDeterminingPingsAndPlayerCountState(ConnectionEvent connectionEvent)
		{
		}

		private void ProcessConnectedAndWaitingState(ConnectionEvent connectionEvent)
		{
		}

		private void ProcessDisconnectingFromRoomState(ConnectionEvent connectionEvent)
		{
		}

		private void ProcessJoiningPublicRoomState(ConnectionEvent connectionEvent)
		{
		}

		private void ProcessJoiningSpecificRoomState(ConnectionEvent connectionEvent)
		{
		}

		private void ProcessJoiningFriendState(ConnectionEvent connectionEvent)
		{
		}

		private void ProcessInPrivateRoomState(ConnectionEvent connectionEvent)
		{
		}

		private void ProcessInPublicRoomState(ConnectionEvent connectionEvent)
		{
		}

		private void ProcessWrongVersionState(ConnectionEvent connectionEvent)
		{
		}

		private void ProcessState(ConnectionEvent connectionEvent)
		{
		}

		private void InvalidState(ConnectionEvent connectionEvent)
		{
		}

		public void AttemptToJoinPublicRoom(GorillaNetworkJoinTrigger triggeredTrigger)
		{
		}

		public void AttemptToJoinSpecificRoom(string roomID)
		{
		}

		private void JoinPublicRoom(bool joinWithFriends)
		{
		}

		private void JoinSpecificRoom()
		{
		}

		private void DisconnectCleanup()
		{
		}

		public override void OnConnectedToMaster()
		{
		}

		public override void OnJoinedRoom()
		{
		}

		public override void OnJoinRoomFailed(short returnCode, string message)
		{
		}

		public override void OnJoinRandomFailed(short returnCode, string message)
		{
		}

		private void CreatePublicRoom(bool joinWithFriends)
		{
		}

		private void CreatePrivateRoom()
		{
		}

		public override void OnCreateRoomFailed(short returnCode, string message)
		{
		}

		public void ConnectToRegion(string region)
		{
		}

		public void AttemptJoinPublicWithFriends(GorillaNetworkJoinTrigger triggeredTrigger)
		{
		}

		public void AttemptToFollowFriendIntoPub(string userIDToFollow)
		{
		}

		public void AttemptDisconnect()
		{
		}

		private void DisconnectFromRoom(ConnectionState newState)
		{
		}

		public override void OnDisconnected(DisconnectCause cause)
		{
		}

		public void WrongVersion()
		{
		}

		public void OnApplicationQuit()
		{
		}

		private string ReturnRoomName(string currentGameMode)
		{
			return null;
		}

		public byte GetRoomSize(string gameModeName)
		{
			return 0;
		}

		public void StartSearchingForFriend(string userID)
		{
		}

		[IteratorStateMachine(typeof(_003CSearchForFriendToJoin_003Ed__88))]
		private IEnumerator SearchForFriendToJoin(string userID)
		{
			return null;
		}

		public override void OnFriendListUpdate(List<FriendInfo> friendList)
		{
		}

		private string GetRegionWithLowestPing()
		{
			return null;
		}

		public int TotalUsers()
		{
			return 0;
		}

		[IteratorStateMachine(typeof(_003CUpdatePlayerCount_003Ed__92))]
		private IEnumerator UpdatePlayerCount(bool leaving = false)
		{
			return null;
		}
	}
}
