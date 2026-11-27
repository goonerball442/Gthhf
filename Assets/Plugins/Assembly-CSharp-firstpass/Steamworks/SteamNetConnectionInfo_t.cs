using System.Runtime.InteropServices;

namespace Steamworks
{
	[StructLayout(LayoutKind.Sequential)]
	public struct SteamNetConnectionInfo_t
	{
		public SteamNetworkingIdentity m_identityRemote;

		public long m_nUserData;

		public HSteamListenSocket m_hListenSocket;

		public SteamNetworkingIPAddr m_addrRemote;

		public ushort m__pad1;

		public SteamNetworkingPOPID m_idPOPRemote;

		public SteamNetworkingPOPID m_idPOPRelay;

		public ESteamNetworkingConnectionState m_eState;

		public int m_eEndReason;

		public string m_szEndDebug;

		public string m_szConnectionDescription;

		public uint[] reserved;
	}
}
