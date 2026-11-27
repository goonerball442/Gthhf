using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class PlayerCosmetics : MonoBehaviour
{
	public List<GameObject> Cosmetics;

	[PunRPC]
	private void EnableCosmetic(string cosmeticName)
	{
	}

	[PunRPC]
	private void DisableCosmetic(string cosmeticName)
	{
	}
}
