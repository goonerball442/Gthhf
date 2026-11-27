using Photon.Pun;
using UnityEngine;

public class EnemyController : MonoBehaviourPunCallbacks
{
	public float moveSpeed;

	public float jumpForce;

	public float jumpInterval;

	public Transform startingPosition;

	private Transform targetPlayer;

	private Rigidbody rb;

	private bool isChasingPlayer;

	private bool isReturningToStart;

	private Vector3 originalPosition;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void ChaseTargetPlayer()
	{
	}

	private void StopMoving()
	{
	}

	private void StartJumping()
	{
	}

	private Transform GetClosestPlayer()
	{
		return null;
	}

	private void ReturnToStart()
	{
	}
}
