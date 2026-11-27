using System.Collections.Generic;
using GorillaLocomotion;
using UnityEngine;
using UnityEngine.XR;

public class ModsScript : MonoBehaviour
{
	public bool Fly;

	public bool CarMonke;

	public bool NormalSpeed;

	public bool FastSpeed;

	public bool FasterSpeed;

	public Player Player;

	public bool CameraHandbool;

	public GameObject CameraHand;

	public bool NoTagFreeze;

	public bool SlideControl;

	public bool RGB;

	[Header("Fly Objects")]
	private List<InputDevice> list;

	private bool flying;

	[Header("Long Arms Stuff")]
	public GameObject targetObject;

	private Vector3 originalScale;

	private Vector3 resetScale;

	[Header("Car Monke")]
	[SerializeField]
	private Rigidbody GorillaPlayer;

	[Range(0f, 500f)]
	[SerializeField]
	private float VroomVroomSpeed;

	[SerializeField]
	private Transform CarDirection;

	[Header("RGB Stuff")]
	public Material material;

	public Color[] colors;

	private int currentColorindex;

	private int targetColorindex;

	private float targetPoint;

	public float time;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void ResizeObject()
	{
	}

	private void ResetObject()
	{
	}

	private void Update()
	{
	}

	private void Transition()
	{
	}
}
