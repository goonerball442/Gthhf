using Photon.Pun;
using UnityEngine;

public class GorillaFireball : GorillaThrowable, IPunInstantiateMagicCallback
{
	public float maxExplosionScale;

	public float totalExplosionTime;

	public float gravityStrength;

	private bool canExplode;

	private float explosionStartTime;

	public override void Start()
	{
	}

	private void Update()
	{
	}

	public override void LateUpdate()
	{
	}

	public override void ThrowThisThingo()
	{
	}

	private new void OnCollisionEnter(Collision collision)
	{
	}

	public void LocalExplode()
	{
	}

	public void OnPhotonInstantiate(PhotonMessageInfo info)
	{
	}

	[PunRPC]
	public void Explode()
	{
	}
}
