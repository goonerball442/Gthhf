using System.Runtime.InteropServices;

namespace Steamworks
{
	[StructLayout(0, Pack = 8, Size = 8)]
	public struct FriendSessionStateInfo_t
	{
		public uint m_uiOnlineSessionInstances;

		public byte m_uiPublishedToFriendsSessionInstance;
	}
}
