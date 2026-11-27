using Photon.Pun;
using UnityEngine;

public class GorillaThrowingRock : GorillaThrowable, IPunInstantiateMagicCallback
{
	public float bonkSpeedMin;

	public float bonkSpeedMax;

	public VRRig hitRig;

	public void OnPhotonInstantiate(PhotonMessageInfo info)
	{
	}

	public override void OnCollisionEnter(Collision collision)
	{
	}

	public void OnTriggerEnter(Collider other)
	{
	}
}
