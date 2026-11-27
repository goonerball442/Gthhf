using UnityEngine;

namespace MyNamespace
{
	public class MonkePhysicsGrab : MonoBehaviour
	{
		[Header("script made by The Kachow DO NOT STEAL")]
		[Header("Give credits to The Kachow")]
		public Collider LeftHand;

		public Collider RightHand;

		public GameObject Grabbable;

		public bool UseNozzleAndLineRenderer;

		public Transform Nozzle;

		public float ThrowForce;

		public LineRenderer LineRenderer;

		private bool _isGrabbing;

		private Transform _originalParent;

		private Rigidbody _grabbableRigidbody;

		private void Start()
		{
		}

		private void Update()
		{
		}
	}
}
