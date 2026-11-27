using Photon.Pun;
using UnityEngine;
using UnityEngine.XR;

public class GorillaTargetDrop : MonoBehaviourPunCallbacks
{
	public XRNode controllerNode;

	public GameObject targetObject;

	public GameObject targetPrefab;

	private bool isTargetSpawned;

	private GameObject spawnedTarget;

	private Transform targetTransform;

	private Vector3 originalPosition;

	private Quaternion originalRotation;

	private Vector3 originalScale;

	private void Start()
	{
	}

	private void Update()
	{
	}

	[PunRPC]
	private void SpawnTargetRPC(Vector3 position, Quaternion rotation)
	{
	}

	[PunRPC]
	private void DestroyTargetRPC()
	{
	}
}
