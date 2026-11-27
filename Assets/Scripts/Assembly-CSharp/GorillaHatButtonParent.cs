using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class GorillaHatButtonParent : MonoBehaviourPunCallbacks, IInRoomCallbacks
{
	public GorillaHatButton[] hatButtons;

	public GameObject[] adminObjects;

	public string hat;

	public string face;

	public string badge;

	public bool initialized;

	public GorillaLevelScreen screen;

	public void Start()
	{
	}

	public void LateUpdate()
	{
	}

	public void PressButton(bool isOn, GorillaHatButton.HatButtonType buttonType, string buttonValue)
	{
	}

	private void UpdateButtonState()
	{
	}
}
