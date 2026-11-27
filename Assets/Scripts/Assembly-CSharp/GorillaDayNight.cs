using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

public class GorillaDayNight : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CLightMapSet_003Ed__25 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GorillaDayNight _003C_003E4__this;

		public int setFirstData;

		public int setSecondData;

		public float setLerp;

		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CLightMapSet_003Ed__25(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	public static GorillaDayNight instance;

	public GorillaLightmapData[] lightmapDatas;

	private LightmapData[] workingLightMapDatas;

	private LightmapData workingLightMapData;

	public float lerpValue;

	public bool done;

	public bool finishedStep;

	private Color[] fromPixels;

	private Color[] toPixels;

	private Color[] mixedPixels;

	public int firstData;

	public int secondData;

	public int i;

	public int j;

	public int k;

	public int l;

	private Thread lightsThread;

	private Thread dirsThread;

	public bool test;

	public bool working;

	public void Awake()
	{
	}

	public void Update()
	{
	}

	public void DoWork()
	{
	}

	public void DoLightsStep()
	{
	}

	public void DoDirsStep()
	{
	}

	[IteratorStateMachine(typeof(_003CLightMapSet_003Ed__25))]
	private IEnumerator LightMapSet(int setFirstData, int setSecondData, float setLerp)
	{
		return null;
	}
}
