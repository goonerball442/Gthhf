using Photon.Pun;
using UnityEngine;

public class NetworkPlayerSpawner : MonoBehaviourPunCallbacks
{
	[HideInInspector]
	public GameObject spawnedPlayerPrefab;

	[HideInInspector]
	public bool isPlayerSpwaned;

	public Transform rigHead;

	public Transform rigLeftHand;

	public Transform rigRightHand;

	private Transform head;

	private Transform leftHand;

	private Transform rightHand;

	private Transform mIK;

	private new PhotonView photonView;

	private void Update()
	{
	}

	private void MapPosition(Transform target, Transform rigTarget)
	{
	}

	public override void OnJoinedRoom()
	{
	}

	public override void OnLeftRoom()
	{
	}
}
