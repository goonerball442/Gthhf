using System.Collections.Generic;
using Photon.Realtime;
using UnityEngine;

public class GorillaParent : MonoBehaviour
{
	public GameObject tagUI;

	public GameObject playerParent;

	public GameObject vrrigParent;

	public static GorillaParent instance;

	public List<VRRig> vrrigs;

	public Dictionary<Player, VRRig> vrrigDict;

	private int i;

	public void Awake()
	{
	}

	public void Update()
	{
	}
}
