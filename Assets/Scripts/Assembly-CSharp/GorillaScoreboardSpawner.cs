using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class GorillaScoreboardSpawner : MonoBehaviourPunCallbacks
{
	public string gameType;

	public bool includeMMR;

	public GameObject scoreboardPrefab;

	public GameObject notInRoomText;

	public GameObject controllingParentGameObject;

	public bool isActive;

	public GorillaScoreBoard currentScoreboard;

	public bool IsCurrentScoreboard()
	{
		return false;
	}

	public override void OnJoinedRoom()
	{
	}

	public override void OnDisconnected(DisconnectCause cause)
	{
	}

	public void Update()
	{
	}

	public override void OnLeftRoom()
	{
	}
}
