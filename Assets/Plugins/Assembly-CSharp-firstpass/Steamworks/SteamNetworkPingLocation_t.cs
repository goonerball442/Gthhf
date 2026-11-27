using System.Runtime.InteropServices;

namespace Steamworks
{
	[StructLayout(LayoutKind.Sequential)]
	public struct SteamNetworkPingLocation_t
	{
		public byte[] m_data;
	}
}
