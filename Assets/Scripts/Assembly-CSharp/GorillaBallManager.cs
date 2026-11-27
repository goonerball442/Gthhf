using Photon.Realtime;
using UnityEngine;

public class GorillaBallManager : GorillaGameManager, IInRoomCallbacks, IMatchmakingCallbacks
{
	public Vector3 ballAnchor;

	public override void Awake()
	{
	}
}
