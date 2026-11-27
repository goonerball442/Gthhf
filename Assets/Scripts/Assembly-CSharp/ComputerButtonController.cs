using TMPro;
using UnityEngine;

public class ComputerButtonController
{
	[Header("Name Filter JSON (ONLY FOR ENTER BUTTON)")]
	public string jsonURL;

	[Header("Computer TextField")]
	public TextMeshPro textField;

	[Header("Button")]
	public bool isCharButton;

	public string buttonCharacter;

	public bool isEnter;

	public bool isBackspace;

	public void OnTriggerEnter()
	{
	}
}
