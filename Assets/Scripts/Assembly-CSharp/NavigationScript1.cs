using UnityEngine;
using UnityEngine.AI;

public class NavigationScript1 : MonoBehaviour
{
	public string targetTag;

	public GameObject Enemy;

	private int destPoint;

	public NavMeshAgent agent;

	public Transform[] points;

	public float DetectionRange;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void CheckForPlayerInRange()
	{
	}

	private void Wander()
	{
	}

	private void Chase(GameObject target)
	{
	}

	private GameObject FindNearestEnemyWithTag(string tag)
	{
		return null;
	}

	private void OnDrawGizmosSelected()
	{
	}
}
