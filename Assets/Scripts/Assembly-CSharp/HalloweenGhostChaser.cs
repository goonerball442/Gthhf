using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class HalloweenGhostChaser : MonoBehaviourPunCallbacks, IInRoomCallbacks, IPunObservable, IOnPhotonViewOwnerChange, IPhotonViewCallback
{
	public enum ChaseState
	{
		Dormant = 1,
		InitialRise = 2,
		Gong = 4,
		Chasing = 8,
		Grabbing = 0x10
	}

	public Transform followTarget;

	public Transform childGhost;

	public float velocityStep;

	public float currentSpeed;

	public float velocityIncreaseTime;

	public float riseDistance;

	public float summonDistance;

	public float timeEncircled;

	public float lastSummonCheck;

	public float timeGongStarted;

	public float summoningDuration;

	public float summoningCheckCountdown;

	public float gongDuration;

	public int summonCount;

	public bool wasSurroundedLastCheck;

	public AudioSource laugh;

	public List<Player> possibleTarget;

	public AudioClip defaultLaugh;

	public AudioClip deepLaugh;

	public AudioClip gong;

	public Vector3 noisyOffset;

	public Vector3 leftArmGrabbingLocal;

	public Vector3 rightArmGrabbingLocal;

	public Vector3 leftHandGrabbingLocal;

	public Vector3 rightHandGrabbingLocal;

	public Vector3 leftHandStartingLocal;

	public Vector3 rightHandStartingLocal;

	public Vector3 ghostOffsetGrabbingLocal;

	public Vector3 ghostStartingEulerRotation;

	public Vector3 ghostGrabbingEulerRotation;

	public float maxTimeToNextHeadAngle;

	public float lastHeadAngleTime;

	public float nextHeadAngleTime;

	public float nextTimeToChasePlayer;

	public float maxNextTimeToChasePlayer;

	public float timeRiseStarted;

	public float totalTimeToRise;

	public float catchDistance;

	public float grabTime;

	public float grabDuration;

	public float grabSpeed;

	public float minGrabCooldown;

	public float lastSpeedIncreased;

	public Vector3[] headEulerAngles;

	public Transform skullTransform;

	public Transform leftArm;

	public Transform rightArm;

	public Transform leftHand;

	public Transform rightHand;

	public Transform[] spawnTransforms;

	public Transform[] spawnTransformOffsets;

	public Player targetPlayer;

	public GameObject ghostBody;

	public ChaseState currentState;

	public ChaseState lastState;

	public int spawnIndex;

	public Player grabbedPlayer;

	public Material ghostMaterial;

	public Color defaultColor;

	public Color summonedColor;

	public bool isSummoned;

	private void Awake()
	{
	}

	private void InitializeGhost()
	{
	}

	private void LateUpdate()
	{
	}

	public void UpdateState()
	{
	}

	private void ChangeState(ChaseState newState)
	{
	}

	private void SetInitialSpawnPoint()
	{
	}

	private void ChooseRandomTarget()
	{
	}

	private void SetInitialRotations()
	{
	}

	private void MoveHead()
	{
	}

	private void RiseHost()
	{
	}

	private void RiseGrabbedPlayer()
	{
	}

	private void ChaseHost()
	{
	}

	private void MoveBodyShared()
	{
	}

	private void GrabBodyShared()
	{
	}

	private void Photon_002EPun_002EIPunObservable_002EOnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
	}

	private void Photon_002EPun_002EIOnPhotonViewOwnerChange_002EOnOwnerChange(Player newOwner, Player previousOwner)
	{
	}

	public override void OnJoinedRoom()
	{
	}
}
