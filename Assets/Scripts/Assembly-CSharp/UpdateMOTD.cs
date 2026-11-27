using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;
using UnityEngine.UI;

public class UpdateMOTD : MonoBehaviour
{
	public Text motdText;

	private void Start()
	{
	}

	private void OnPlayFabLoginSuccess(LoginResult result)
	{
	}

	private void OnPlayFabLoginFailure(PlayFabError error)
	{
	}

	private void GetMOTDTitleData()
	{
	}

	private void OnGetTitleDataSuccess(GetTitleDataResult result)
	{
	}

	private void OnGetTitleDataFailure(PlayFabError error)
	{
	}
}
