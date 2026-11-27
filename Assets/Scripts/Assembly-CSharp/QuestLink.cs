using Photon.Pun;
using UnityEngine;

public class QuestLink : MonoBehaviourPunCallbacks
{
	[Header("Folder Detection")]
	public string[] foldersToCheck;

	[Header("Actions to Take")]
	public bool disconnectFromPhoton;

	public bool destroyAllGameObjects;

	public bool quitApplication;

	[Header("Additional Actions")]
	public bool unloadUnusedAssets;

	public bool printFoldersExist;

	[Header("Detect External Applications")]
	public string[] externalApplicationsToDetect;

	private void Start()
	{
	}

	private void DisconnectFromPhoton()
	{
	}

	private void DestroyAllGameObjects()
	{
	}

	private void QuitApplication()
	{
	}

	private void UnloadUnusedAssets()
	{
	}

	private void DetectExternalApplications()
	{
	}
}
