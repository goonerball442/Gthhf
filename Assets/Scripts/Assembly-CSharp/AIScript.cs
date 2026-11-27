using UnityEngine;

public class AIScript : MonoBehaviour
{
	public float speed;

	public float detectionRadius;

	public float groundCheckOffset;

	public LayerMask groundMask;

	public string playerTag;

	public GameObject originalPosition;

	private Transform player;

	private bool isPlayerInRange;

	private bool isReturning;

	private Vector3 targetPoint;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void MoveTowards(Vector3 point)
	{
	}

	private void OnDrawGizmosSelected()
	{
	}
}
