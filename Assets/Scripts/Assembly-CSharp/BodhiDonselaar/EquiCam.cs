using UnityEngine;

namespace BodhiDonselaar
{
	[RequireComponent(typeof(Camera))]
	public class EquiCam : MonoBehaviour
	{
		public enum Size
		{
			High = 2048,
			Default = 1024,
			Low = 512,
			Minimum = 256
		}

		private static Material equi;

		public Size RenderResolution;

		private RenderTexture cubemap;

		private Camera cam;

		private GameObject child;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnRenderImage(RenderTexture src, RenderTexture des)
		{
		}

		private void New()
		{
		}
	}
}
