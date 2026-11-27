using Photon.Pun;
using UnityEngine;
using UnityEngine.XR;

public class GorillaThrowable : MonoBehaviourPun, IPunObservable, IPhotonViewCallback
{
	public int trackingHistorySize;

	public float throwMultiplier;

	public float throwMagnitudeLimit;

	private Vector3[] velocityHistory;

	private Vector3[] headsetVelocityHistory;

	private Vector3[] positionHistory;

	private Vector3[] headsetPositionHistory;

	private Vector3[] rotationHistory;

	private Vector3[] rotationalVelocityHistory;

	private Vector3 previousPosition;

	private Vector3 previousRotation;

	private Vector3 previousHeadsetPosition;

	private int currentIndex;

	private Vector3 currentVelocity;

	private Vector3 currentHeadsetVelocity;

	private Vector3 currentRotationalVelocity;

	public Vector3 denormalizedVelocityAverage;

	private Vector3 denormalizedHeadsetVelocityAverage;

	private Vector3 denormalizedRotationalVelocityAverage;

	private Transform headsetTransform;

	private Vector3 targetPosition;

	private Quaternion targetRotation;

	public bool initialLerp;

	public float lerpValue;

	public float lerpDistanceLimit;

	public bool isHeld;

	public Rigidbody rigidbody;

	private int loopIndex;

	private Transform transformToFollow;

	private Vector3 offset;

	private Quaternion offsetRotation;

	public AudioSource audioSource;

	public int timeLastReceived;

	public bool synchThrow;

	public float tempFloat;

	public Transform grabbingTransform;

	public float pickupLerp;

	public float minVelocity;

	public float maxVelocity;

	public float minVolume;

	public float maxVolume;

	public bool isLinear;

	public float linearMax;

	public float exponThrowMultMax;

	public int bounceAudioClip;

	public virtual void Start()
	{
	}

	public virtual void LateUpdate()
	{
	}

	private void IsHandPushing(XRNode node)
	{
	}

	private void StoreHistories()
	{
	}

	public virtual void Grabbed(Transform grabTransform)
	{
	}

	public virtual void ThrowThisThingo()
	{
	}

	private void Photon_002EPun_002EIPunObservable_002EOnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
	}

	public virtual void OnCollisionEnter(Collision collision)
	{
	}

	[PunRPC]
	public void PlaySurfaceHit(int soundIndex, float tapVolume)
	{
	}

	public float InterpolateVolume()
	{
		return 0f;
	}
}
