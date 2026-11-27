using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Photon.Pun;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

namespace GorillaNetworking
{
	public class GorillaComputer : MonoBehaviourPunCallbacks
	{
		public enum ComputerState
		{
			Startup = 0,
			Color = 1,
			Name = 2,
			Turn = 3,
			Mic = 4,
			Room = 5,
			Queue = 6,
			Group = 7,
			Voice = 8,
			Credits = 9,
			Visuals = 10,
			Discord = 11
		}

		[CompilerGenerated]
		private sealed class _003CButtonColorUpdate_003Ed__72 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GorillaComputer _003C_003E4__this;

			public GorillaKeyboardButton button;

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
			public _003CButtonColorUpdate_003Ed__72(int _003C_003E1__state)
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

		public static GorillaComputer instance;

		public bool tryGetTimeAgain;

		public Material unpressedMaterial;

		public Material pressedMaterial;

		public string currentTextField;

		public float buttonFadeTime;

		public Text offlineScoreboard;

		public Text screenText;

		public Text functionSelectText;

		public Text wallScreenText;

		public Text tutorialWallScreenText;

		public Text offlineVRRigNametagText;

		public string versionText;

		public string versionMismatch;

		public string unableToConnect;

		public Material wrongVersionMaterial;

		public MeshRenderer wallScreenRenderer;

		public MeshRenderer tutorialWallScreenRenderer;

		public MeshRenderer computerScreenRenderer;

		public MeshRenderer scoreboardRenderer;

		public GorillaLevelScreen[] levelScreens;

		public long startupMillis;

		public Text currentGameModeText;

		public PhotonNetworkController networkController;

		public float updateCooldown;

		public float lastUpdateTime;

		public bool isConnectedToMaster;

		public ComputerState currentState;

		private int usersBanned;

		public Text motdText;

		private float redValue;

		private string redText;

		private float blueValue;

		private string blueText;

		private float greenValue;

		private string greenText;

		private int colorCursorLine;

		public string savedName;

		public string currentName;

		private string[] exactOneWeek;

		private string[] anywhereOneWeek;

		private string[] anywhereTwoWeek;

		[SerializeField]
		public TextAsset exactOneWeekFile;

		public TextAsset anywhereOneWeekFile;

		public TextAsset anywhereTwoWeekFile;

		public string roomToJoin;

		public bool roomFull;

		private int turnValue;

		private string turnType;

		private SnapTurnProviderBase gorillaTurn;

		public string pttType;

		public string currentQueue;

		public string groupMapJoin;

		public GorillaFriendCollider friendJoinCollider;

		public GorillaNetworkJoinTrigger caveMapTrigger;

		public GorillaNetworkJoinTrigger forestMapTrigger;

		public GorillaNetworkJoinTrigger canyonMapTrigger;

		public GorillaNetworkJoinTrigger cityMapTrigger;

		public GorillaNetworkJoinTrigger mountainMapTrigger;

		public string voiceChatOn;

		public ModeSelectButton[] modeSelectButtons;

		public string currentGameMode;

		public bool disableParticles;

		public object allowedMapsToJoin
		{
			[CompilerGenerated]
			get
			{
				return null;
			}
			[CompilerGenerated]
			internal set
			{
			}
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		public void OnConnectedToMasterStuff()
		{
		}

		public void PressButton(GorillaKeyboardButton buttonPressed)
		{
		}

		[IteratorStateMachine(typeof(_003CButtonColorUpdate_003Ed__72))]
		private IEnumerator ButtonColorUpdate(GorillaKeyboardButton button)
		{
			return null;
		}

		private void InitializeStartupState()
		{
		}

		private void InitializeRoomState()
		{
		}

		private void InitializeColorState()
		{
		}

		private void InitializeNameState()
		{
		}

		private void InitializeTurnState()
		{
		}

		private void InitializeMicState()
		{
		}

		private void InitializeQueueState()
		{
		}

		private void InitializeGroupState()
		{
		}

		private void InitializeVoiceState()
		{
		}

		private void InitializeGameMode()
		{
		}

		private void InitializeVisualsState()
		{
		}

		private void SwitchToColorState()
		{
		}

		private void SwitchToRoomState()
		{
		}

		private void SwitchToNameState()
		{
		}

		private void SwitchToTurnState()
		{
		}

		private void SwitchToMicState()
		{
		}

		private void SwitchToQueueState()
		{
		}

		private void SwitchToGroupState()
		{
		}

		private void SwitchToVoiceState()
		{
		}

		private void SwitchToCreditsState()
		{
		}

		private void SwitchToVisualsState()
		{
		}

		private void ProcessStartupState(GorillaKeyboardButton buttonPressed)
		{
		}

		private void ProcessColorState(GorillaKeyboardButton buttonPressed)
		{
		}

		public void ProcessNameState(GorillaKeyboardButton buttonPressed)
		{
		}

		private void ProcessRoomState(GorillaKeyboardButton buttonPressed)
		{
		}

		private void ProcessTurnState(GorillaKeyboardButton buttonPressed)
		{
		}

		private void ProcessMicState(GorillaKeyboardButton buttonPressed)
		{
		}

		private void ProcessQueueState(GorillaKeyboardButton buttonPressed)
		{
		}

		private void ProcessGroupState(GorillaKeyboardButton buttonPressed)
		{
		}

		private void ProcessVoiceState(GorillaKeyboardButton buttonPressed)
		{
		}

		private void ProcessVisualsState(GorillaKeyboardButton buttonPressed)
		{
		}

		private void ProcessCreditsState(GorillaKeyboardButton buttonPressed)
		{
		}

		private void UpdateScreen()
		{
		}

		private void UpdateFunctionScreen()
		{
		}

		private void OnReturnCurrentVersion(ExecuteCloudScriptResult result)
		{
		}

		private bool CheckAutoBanList(string nameToCheck)
		{
			return false;
		}

		private void BanMe(int hours, string nameToCheck)
		{
		}

		private void OnReturnBan(ExecuteCloudScriptResult result)
		{
		}

		public void GeneralFailureMessage(string failMessage)
		{
		}

		private static void OnErrorShared(PlayFabError error)
		{
		}

		private void GetCurrentTime()
		{
		}

		private void OnGetTimeSuccess(GetTimeResult result)
		{
		}

		private void OnGetTimeFailure(PlayFabError error)
		{
		}

		public void OnModeSelectButtonPress(string gameMode)
		{
		}

		public void OnGroupJoinButtonPress(string gameMode, GorillaFriendCollider chosenFriendJoinCollider)
		{
		}

		public void SaveModAccountData()
		{
		}
	}
}
