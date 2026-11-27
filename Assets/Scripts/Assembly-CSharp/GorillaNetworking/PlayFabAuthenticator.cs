using System.Collections.Generic;
using PlayFab;
using PlayFab.ClientModels;
using Steamworks;
using UnityEngine;
using UnityEngine.UI;

namespace GorillaNetworking
{
	public class PlayFabAuthenticator : MonoBehaviour
	{
		public static PlayFabAuthenticator instance;

		public bool isTestAccount;

		public string testAccountName;

		public GorillaNetworkJoinTrigger testJoin;

		public string testRoomToJoin;

		public string testGameMode;

		public string _playFabPlayerIdCache;

		private string _displayName;

		public string userID;

		private string orgScopedID;

		private string userToken;

		public GorillaComputer gorillaComputer;

		private byte[] m_Ticket;

		private uint m_pcbTicket;

		public Text debugText;

		public bool screenDebugMode;

		public bool loginFailed;

		public GameObject emptyObject;

		private HAuthTicket m_HAuthTicket;

		private byte[] ticketBlob;

		private uint ticketSize;

		public string expectedTitleID;

		public List<GameObject> Cosmetics;

		protected Callback<GetAuthSessionTicketResponse_t> m_GetAuthSessionTicketResponse;

		public void Awake()
		{
		}

		public void AuthenticateWithPlayFab()
		{
		}

		private void RequestPhotonToken(LoginResult obj)
		{
		}

		private void AuthenticateWithPhoton(GetPhotonAuthenticationTokenResult obj)
		{
		}

		private void OnPlayFabError(PlayFabError obj)
		{
		}

		public void LogMessage(string message)
		{
		}

		private void GetPlayerDisplayName(string playFabId)
		{
		}

		public void SetDisplayName(string playerName)
		{
		}

		public void ScreenDebug(string debugString)
		{
		}

		public void ScreenDebugClear()
		{
		}

		public string GetSteamAuthTicket()
		{
			return null;
		}

		private void OnGetAuthSessionTicketResponse()
		{
		}

		private void Start()
		{
		}
	}
}
