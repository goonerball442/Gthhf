using System;
using System.Runtime.InteropServices;
using AOT;
using UnityEngine;

public class OculusSpatializerUnity : MonoBehaviour
{
	public delegate void AudioRaycastCallback(Vector3 origin, Vector3 direction, out Vector3 point, out Vector3 normal, IntPtr data);

	public LayerMask layerMask;

	public bool visualizeRoom;

	private bool roomVisualizationInitialized;

	public int raysPerSecond;

	public float roomInterpSpeed;

	public float maxWallDistance;

	public int rayCacheSize;

	public bool dynamicReflectionsEnabled;

	private float particleSize;

	private float particleOffset;

	private GameObject room;

	private Renderer[] wallRenderer;

	private float[] dims;

	private float[] coefs;

	private const int HIT_COUNT = 2048;

	private Vector3[] points;

	private Vector3[] normals;

	private ParticleSystem sys;

	private ParticleSystem.Particle[] particles;

	private static LayerMask gLayerMask;

	private const string strOSP = "AudioPluginOculusSpatializer";

	private static Vector3 swapHandedness(Vector3 vec)
	{
		return default(Vector3);
	}

	[MonoPInvokeCallback(typeof(AudioRaycastCallback))]
	private static void AudioRaycast(Vector3 origin, Vector3 direction, out Vector3 point, out Vector3 normal, IntPtr data)
	{
		point = default(Vector3);
		normal = default(Vector3);
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}

	private void inititalizeRoomVisualization()
	{
	}

	[PreserveSig]
	private static extern int OSP_Unity_AssignRaycastCallback(AudioRaycastCallback callback, IntPtr data);

	[PreserveSig]
	private static extern int OSP_Unity_AssignRaycastCallback(IntPtr callback, IntPtr data);

	[PreserveSig]
	private static extern int OSP_Unity_SetDynamicRoomRaysPerSecond(int RaysPerSecond);

	[PreserveSig]
	private static extern int OSP_Unity_SetDynamicRoomInterpSpeed(float InterpSpeed);

	[PreserveSig]
	private static extern int OSP_Unity_SetDynamicRoomMaxWallDistance(float MaxWallDistance);

	[PreserveSig]
	private static extern int OSP_Unity_SetDynamicRoomRaysRayCacheSize(int RayCacheSize);

	[PreserveSig]
	private static extern int OSP_Unity_UpdateRoomModel(float wetLevel);

	[PreserveSig]
	private static extern int OSP_Unity_GetRoomDimensions(float[] roomDimensions, float[] reflectionsCoefs, out Vector3 position);

	[PreserveSig]
	private static extern int OSP_Unity_GetRaycastHits(Vector3[] points, Vector3[] normals, int length);
}
