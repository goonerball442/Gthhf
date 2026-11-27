using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class Mods : MonoBehaviour
{
	private List<InputDevice> list;

	private bool flying;

	[Header("bools of mods [EDITED BY FANTAS]")]
	public bool IsGhostMonk;

	public GameObject GorillaPlayer;

	public bool UpAndDown;

	public bool IsFlyMonk;

	public bool NoTagFreeze;

	public bool TagFreeze;

	public bool SlideControl;

	public bool NoSlideControl;

	public bool WalkFreeze;

	public bool Longarms;

	public bool normalarms;

	public bool ShakeHand;

	public bool SpazHead;

	public bool InvisSelf;

	private Quaternion Spaz()
	{
		return default(Quaternion);
	}

	private void Update()
	{
	}
}
