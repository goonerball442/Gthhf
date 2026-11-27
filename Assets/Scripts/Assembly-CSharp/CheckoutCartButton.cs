using UnityEngine;
using UnityEngine.UI;

public class CheckoutCartButton : GorillaPressableButton
{
	public CosmeticsController.CosmeticItem currentCosmeticItem;

	public Image currentImage;

	public MeshRenderer button;

	public Material blank;

	public string noCosmeticText;

	public Text buttonText;

	public override void Start()
	{
	}

	public override void UpdateColor()
	{
	}

	public override void ButtonActivation()
	{
	}
}
