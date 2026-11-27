using System.Diagnostics;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Photon.Pun;
using Photon.Realtime;

public class PlayerTracker : MonoBehaviourPunCallbacks
{
	[StructLayout(3)]
	[CompilerGenerated]
	private struct _003CPostToDiscord_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public string message;

		public PlayerTracker _003C_003E4__this;

		private HttpClient _003Cclient_003E5__2;

		private TaskAwaiter<HttpResponseMessage> _003C_003Eu__1;

		private void MoveNext()
		{
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	private string webhookUrl;

	public override void OnPlayerEnteredRoom(Player newPlayer)
	{
	}

	private string GetPlayerCode(Player player)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CPostToDiscord_003Ed__3))]
	private void PostToDiscord(string message)
	{
	}
}
