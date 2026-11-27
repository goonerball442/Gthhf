using UnityEngine;

public class GorillaLightmapData : MonoBehaviour
{
	[SerializeField]
	public Texture2D[] dirTextures;

	[SerializeField]
	public Texture2D[] lightTextures;

	public Color[][] lights;

	public Color[][] dirs;

	public bool done;

	public void Awake()
	{
	}
}
