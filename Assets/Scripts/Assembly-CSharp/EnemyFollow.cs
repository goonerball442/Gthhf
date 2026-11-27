using Photon.Pun;
using UnityEngine;
using UnityEngine.AI;

public class EnemyFollow : MonoBehaviourPunCallbacks
{
	public float detectRange;

	public float attackRange;

	public float speed;

	private NavMeshAgent agent;

	private Transform target;

	private void Start()
	{
	}

	private void Update()
	{
	}
}
