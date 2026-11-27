using UnityEngine;
using UnityEngine.UI;

public class GorillaPressableButton : MonoBehaviour
{
	public Material pressedMaterial;

	public Material unpressedMaterial;

	public MeshRenderer buttonRenderer;

	public bool isOn;

	public float debounceTime;

	public float touchTime;

	public bool testPress;

	[TextArea]
	public string offText;

	[TextArea]
	public string onText;

	public Text myText;

	public virtual void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerEnter(Collider collider)
	{
	}

	public virtual void UpdateColor()
	{
	}

	public virtual void ButtonActivation()
	{
	}
}
