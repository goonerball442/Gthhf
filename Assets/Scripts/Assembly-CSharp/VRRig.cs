using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI;

public class VRRig : MonoBehaviourPun, IPunObservable, IPunInstantiateMagicCallback
{
	public VRMap head;

	public VRMap rightHand;

	public VRMap leftHand;

	public VRMapThumb leftThumb;

	public VRMapIndex leftIndex;

	public VRMapMiddle leftMiddle;

	public VRMapThumb rightThumb;

	public VRMapIndex rightIndex;

	public VRMapMiddle rightMiddle;

	public bool isOfflineVRRig;

	public GameObject mainCamera;

	public Transform playerOffsetTransform;

	public int SDKIndex;

	public bool isMyPlayer;

	public AudioSource leftHandPlayer;

	public AudioSource rightHandPlayer;

	public AudioSource tagSound;

	[SerializeField]
	private float ratio;

	public Transform headConstraint;

	public Vector3 headBodyOffset;

	public GameObject headMesh;

	public Vector3 syncPos;

	public Quaternion syncRotation;

	public AudioClip[] clipToPlay;

	public AudioClip[] handTapSound;

	public int currentMatIndex;

	public int setMatIndex;

	private int tempMatIndex;

	public float lerpValueFingers;

	public float lerpValueBody;

	public GameObject backpack;

	public Transform leftHandTransform;

	public Transform rightHandTransform;

	public SkinnedMeshRenderer mainSkin;

	public Player myPlayer;

	public GameObject spectatorSkin;

	public int handSync;

	public Material[] materialsToChangeTo;

	public float red;

	public float green;

	public float blue;

	public string playerName;

	public Text playerText;

	public bool showName;

	public GameObject[] cosmetics;

	public string concatStringOfCosmeticsAllowed;

	public bool initializedCosmetics;

	public string badge;

	public string face;

	public string hat;

	public string tryOnRoomBadge;

	public string tryOnRoomFace;

	public string tryOnRoomHat;

	public bool inTryOnRoom;

	public bool muted;

	private float timeSpawned;

	public float doNotLerpConstant;

	public string tempString;

	private Player tempPlayer;

	private float[] speedArray;

	public ParticleSystem lavaParticleSystem;

	public ParticleSystem rockParticleSystem;

	public ParticleSystem iceParticleSystem;

	public string tempItemName;

	public CosmeticsController.CosmeticItem tempItem;

	public string tempItemId;

	public int tempItemCost;

	public float bonkTime;

	public float bonkCooldown;

	public bool isQuitting;

	public GameObject huntComputer;

	public bool kickMe;

	private void Start()
	{
	}

	private void LateUpdate()
	{
	}

	public void OnDestroy()
	{
	}

	public void SetHeadBodyOffset()
	{
	}

	public void VRRigResize(float ratioVar)
	{
	}

	public int ReturnHandPosition()
	{
		return 0;
	}

	private void Photon_002EPun_002EIPunInstantiateMagicCallback_002EOnPhotonInstantiate(PhotonMessageInfo info)
	{
	}

	private void Photon_002EPun_002EIPunObservable_002EOnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
	}

	[PunRPC]
	public void ChangeMaterial(int materialIndex, PhotonMessageInfo info)
	{
	}

	[PunRPC]
	public void ChangeMaterialLocal(int materialIndex)
	{
	}

	[PunRPC]
	public void InitializeNoobMaterial(float red, float green, float blue, PhotonMessageInfo info)
	{
	}

	public void InitializeNoobMaterialLocal(float red, float green, float blue)
	{
	}

	public string NormalizeName(bool doIt, string text)
	{
		return null;
	}

	[PunRPC]
	public void SetJumpLimit(float maxJumpSpeed, PhotonMessageInfo info)
	{
	}

	public void SetJumpLimitLocal(float maxJumpSpeed)
	{
	}

	[PunRPC]
	public void SetJumpMultiplier(float jumpMultiplier, PhotonMessageInfo info)
	{
	}

	public void SetJumpMultiplierLocal(float jumpMultiplier)
	{
	}

	[PunRPC]
	public void SetTaggedTime(PhotonMessageInfo info)
	{
	}

	[PunRPC]
	public void SetSlowedTime(PhotonMessageInfo info)
	{
	}

	[PunRPC]
	public void SetJoinTaggedTime(PhotonMessageInfo info)
	{
	}

	[PunRPC]
	public void RequestMaterialColor(Player askingPlayer, bool noneBool)
	{
	}

	[PunRPC]
	public void RequestCosmetics(PhotonMessageInfo info)
	{
	}

	[PunRPC]
	public void PlayTagSound(int soundIndex, float soundVolume)
	{
	}

	public void Bonk(int soundIndex, float bonkPercent, PhotonMessageInfo info)
	{
	}

	[PunRPC]
	public void PlayHandTap(int soundIndex, bool isLeftHand, float tapVolume)
	{
	}

	[PunRPC]
	public void UpdateCosmetics(string newBadge, string newFace, string newHat, PhotonMessageInfo info)
	{
	}

	[PunRPC]
	public void UpdateCosmeticsWithTryon(string newBadge, string newFace, string newHat, string tryOnBadge, string tryOnFace, string tryOnHat, PhotonMessageInfo info)
	{
	}

	public void UpdateAllowedCosmetics()
	{
	}

	public void LocalUpdateCosmetics(string newBadge, string newFace, string newHat)
	{
	}

	public void LocalUpdateCosmeticsWithTryon(string newBadge, string newFace, string newHat, string tryOnBadge, string tryOnFace, string tryOnHat)
	{
	}

	private void CheckForEarlyAccess()
	{
	}

	public void SetCosmeticsActive()
	{
	}

	public void GetUserCosmeticsAllowed()
	{
	}

	private void Quitting()
	{
	}
}
