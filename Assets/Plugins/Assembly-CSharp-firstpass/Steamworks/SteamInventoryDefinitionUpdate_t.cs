using System.Runtime.InteropServices;

namespace Steamworks
{
	[StructLayout(LayoutKind.Sequential)]
	[CallbackIdentity(4702)]
	public struct SteamInventoryDefinitionUpdate_t
	{
		public const int k_iCallback = 4702;
	}
}
