using System;
using UnityEngine;

public static class NativeVideoPlayer
{
	public enum PlabackState
	{
		Idle = 1,
		Preparing = 2,
		Buffering = 3,
		Ready = 4,
		Ended = 5
	}

	private static IntPtr? _Activity;

	private static IntPtr? _VideoPlayerClass;

	private static readonly jvalue[] EmptyParams;

	private static IntPtr getIsPlayingMethodId;

	private static IntPtr getCurrentPlaybackStateMethodId;

	private static IntPtr getDurationMethodId;

	private static IntPtr getPlaybackPositionMethodId;

	private static IntPtr setPlaybackPositionMethodId;

	private static jvalue[] setPlaybackPositionParams;

	private static IntPtr playVideoMethodId;

	private static jvalue[] playVideoParams;

	private static IntPtr stopMethodId;

	private static IntPtr resumeMethodId;

	private static IntPtr pauseMethodId;

	private static IntPtr setPlaybackSpeedMethodId;

	private static jvalue[] setPlaybackSpeedParams;

	private static IntPtr setLoopingMethodId;

	private static jvalue[] setLoopingParams;

	private static IntPtr setListenerRotationQuaternionMethodId;

	private static jvalue[] setListenerRotationQuaternionParams;

	private static IntPtr VideoPlayerClass => (IntPtr)0;

	private static IntPtr Activity => (IntPtr)0;

	public static bool IsAvailable => false;

	public static bool IsPlaying => false;

	public static PlabackState CurrentPlaybackState => default(PlabackState);

	public static long Duration => 0L;

	public static long PlaybackPosition
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public static void PlayVideo(string path, string drmLicenseUrl, IntPtr surfaceObj)
	{
	}

	public static void Stop()
	{
	}

	public static void Play()
	{
	}

	public static void Pause()
	{
	}

	public static void SetPlaybackSpeed(float speed)
	{
	}

	public static void SetLooping(bool looping)
	{
	}

	public static void SetListenerRotation(Quaternion rotation)
	{
	}
}
