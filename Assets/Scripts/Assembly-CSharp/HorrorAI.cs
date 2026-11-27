using UnityEngine;
using UnityEngine.AI;

public class HorrorAI : MonoBehaviour
{
	private enum AIState
	{
		Wander = 0,
		Chase = 1
	}

	[Header("SCRIPT MADE BY GRAYSON DO NOT SHARE IT")]
	[SerializeField]
	private NavMeshAgent mob;

	public string targetTag;

	public float instanceY;

	public AudioSource roar;

	public float chaseRange;

	public float wanderRange;

	public float enemySpeed;

	private Vector3 randomDestination;

	private AIState currentState;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private Transform GetClosestTarget(GameObject[] targets)
	{
		return null;
	}

	private void Wander()
	{
	}

	private void OnDrawGizmosSelected()
	{
	}
}
