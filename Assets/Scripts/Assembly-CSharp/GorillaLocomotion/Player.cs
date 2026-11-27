using System;
using System.Collections.Generic;
using UnityEngine;

namespace GorillaLocomotion
{
	public class Player : MonoBehaviour
	{
		[Serializable]
		public struct MaterialData
		{
			public string matName;

			public bool overrideAudio;

			public AudioClip audio;

			public bool overrideSlidePercent;

			public float slidePercent;
		}

		private static Player _instance;

		public SphereCollider headCollider;

		public CapsuleCollider bodyCollider;

		private float bodyInitialRadius;

		private float bodyInitialHeight;

		private RaycastHit bodyHitInfo;

		public Transform leftHandFollower;

		public Transform rightHandFollower;

		public Transform rightHandTransform;

		public Transform leftHandTransform;

		private Vector3 lastLeftHandPosition;

		private Vector3 lastRightHandPosition;

		public Vector3 lastHeadPosition;

		private Rigidbody playerRigidBody;

		public int velocityHistorySize;

		public float maxArmLength;

		public float unStickDistance;

		public float velocityLimit;

		public float slideVelocityLimit;

		public float maxJumpSpeed;

		public float jumpMultiplier;

		public float minimumRaycastDistance;

		public float defaultSlideFactor;

		public float slidingMinimum;

		public float slideStickDistance;

		public float defaultPrecision;

		public float teleportThresholdNoVel;

		public float frictionConstant;

		public float slideControl;

		public float stickDepth;

		private Vector3[] velocityHistory;

		private int velocityIndex;

		private Vector3 currentVelocity;

		private Vector3 denormalizedVelocityAverage;

		private Vector3 lastPosition;

		public Vector3 rightHandOffset;

		public Vector3 leftHandOffset;

		public Vector3 bodyOffset;

		public LayerMask locomotionEnabledLayers;

		public bool wasLeftHandTouching;

		public bool wasRightHandTouching;

		public bool wasHeadTouching;

		public int currentMaterialIndex;

		public bool leftHandSlide;

		public Vector3 leftHandSlideNormal;

		public bool rightHandSlide;

		public Vector3 rightHandSlideNormal;

		public bool headSlide;

		public Vector3 headSlideNormal;

		public float rightHandSlipPercentage;

		public float leftHandSlipPercentage;

		public float headSlipPercentage;

		public bool wasLeftHandSlide;

		public bool wasRightHandSlide;

		public bool wasHeadSlide;

		public Vector3 rightHandHitPoint;

		public Vector3 leftHandHitPoint;

		public bool debugMovement;

		public bool disableMovement;

		public bool inOverlay;

		public bool didATurn;

		public GameObject turnParent;

		public int leftHandMaterialTouchIndex;

		public GorillaSurfaceOverride leftHandSurfaceOverride;

		public int rightHandMaterialTouchIndex;

		public GorillaSurfaceOverride rightHandSurfaceOverride;

		public GorillaSurfaceOverride currentOverride;

		public List<MaterialData> materialData;

		private bool leftHandColliding;

		private bool rightHandColliding;

		private bool headColliding;

		private Vector3 finalPosition;

		private Vector3 rigidBodyMovement;

		private Vector3 firstIterationLeftHand;

		private Vector3 firstIterationRightHand;

		private Vector3 firstIterationHead;

		private RaycastHit hitInfo;

		private RaycastHit iterativeHitInfo;

		private RaycastHit collisionsInnerHit;

		private float slipPercentage;

		private Vector3 bodyOffsetVector;

		private Vector3 distanceTraveled;

		private Vector3 movementToProjectedAboveCollisionPlane;

		private MeshCollider meshCollider;

		private Mesh collidedMesh;

		private MaterialData foundMatData;

		private string findMatName;

		private int vertex1;

		private int vertex2;

		private int vertex3;

		private List<int> trianglesList;

		private List<Material> materialsList;

		private Dictionary<Mesh, int[]> meshTrianglesDict;

		private int[] sharedMeshTris;

		private float lastRealTime;

		private float calcDeltaTime;

		private float tempRealTime;

		private Vector3 junkNormal;

		private Vector3 slideAverage;

		private Vector3 slideAverageNormal;

		private Vector3 tempVector3;

		private RaycastHit tempHitInfo;

		private RaycastHit junkHit;

		private Vector3 firstPosition;

		private RaycastHit tempIterativeHit;

		private bool collisionsReturnBool;

		private float overlapRadiusFunction;

		private float maxSphereSize1;

		private float maxSphereSize2;

		private Collider[] overlapColliders;

		private int overlapAttempts;

		private int touchPoints;

		private float averageSlipPercentage;

		private Vector3 surfaceDirection;

		public float debugMagnitude;

		public static Player Instance => null;

		private void Awake()
		{
		}

		public void InitializeValues()
		{
		}

		public void FixedUpdate()
		{
		}

		private Vector3 CurrentLeftHandPosition()
		{
			return default(Vector3);
		}

		private Vector3 CurrentRightHandPosition()
		{
			return default(Vector3);
		}

		private Vector3 PositionWithOffset(Transform transformToModify, Vector3 offsetVector)
		{
			return default(Vector3);
		}

		private void LateUpdate()
		{
		}

		private bool IterativeCollisionSphereCast(Vector3 startPosition, float sphereRadius, Vector3 movementVector, out Vector3 endPosition, bool singleHand, out float slipPercentage, out RaycastHit iterativeHitInfo)
		{
			endPosition = default(Vector3);
			slipPercentage = default(float);
			iterativeHitInfo = default(RaycastHit);
			return false;
		}

		private bool CollisionsSphereCast(Vector3 startPosition, float sphereRadius, Vector3 movementVector, out Vector3 finalPosition, out RaycastHit collisionsHitInfo)
		{
			finalPosition = default(Vector3);
			collisionsHitInfo = default(RaycastHit);
			return false;
		}

		public bool IsHandTouching(bool forLeftHand)
		{
			return false;
		}

		public float GetSlidePercentage(RaycastHit raycastHit)
		{
			return 0f;
		}

		public void Turn(float degrees)
		{
		}

		private void StoreVelocities()
		{
		}

		private void AntiTeleportTechnology()
		{
		}

		private bool MaxSphereSizeForNoOverlap(float testRadius, Vector3 checkPosition, out float overlapRadiusTest)
		{
			overlapRadiusTest = default(float);
			return false;
		}
	}
}
