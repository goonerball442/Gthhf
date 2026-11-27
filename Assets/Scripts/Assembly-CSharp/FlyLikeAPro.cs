using UnityEngine;
using easyInputs;

public class FlyLikeAPro : MonoBehaviour
{
	[Header("put gorilla player in, not gorilla rig.")]
	[Header("SCRIPT MADE BY RATEIX. DONT STEAL IT OR YOUR A NERD.")]
	public Rigidbody gorillaPlayer;

	[Header("the hand you want.")]
	public EasyHand hand;

	[Header("speed, i would recommend around 15-25 :thumbsup:")]
	public float speed;

	[Header("controller, if you put in hand left, put in your left hand controller.")]
	public GameObject Controller;

	private void Update()
	{
	}
}
