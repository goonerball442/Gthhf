using System.Collections.Generic;
using GorillaLocomotion;
using UnityEngine;

public class NoClip : MonoBehaviour
{
	private bool Leftplaced;

	private bool Rightplaced;

	private GameObject RightPlatform;

	private GameObject LeftPlatform;

	private Transform Left;

	private Transform Right;

	public Player Gorilla;

	private List<MeshCollider> meshColliders;

	private void Start()
	{
	}

	private void Update()
	{
	}
}
