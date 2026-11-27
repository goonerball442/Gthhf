using System;
using UnityEngine;

public class SynchedMusicController : MonoBehaviour
{
	public int mySeed;

	public System.Random randomNumberGenerator;

	public long minimumWait;

	public int randomInterval;

	public long[] songStartTimes;

	public int[] audioSourcesForPlaying;

	public int[] audioClipsForPlaying;

	public AudioSource audioSource;

	public AudioSource[] audioSourceArray;

	public AudioClip[] songsArray;

	public int lastPlayIndex;

	public long currentTime;

	public bool isMuted;

	public long totalLoopTime;

	public GorillaPressableButton muteButton;

	public bool usingMultipleSongs;

	public bool usingMultipleSources;

	public bool isPlayingCurrently;

	public bool testPlay;

	public bool twoLayer;

	public string locationName;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void StartPlayingSong(long timeStarted, long currentTime)
	{
	}

	private void StartPlayingSongs(long timeStarted, long currentTime)
	{
	}

	private void StartPlayingSong(long timeStarted, long currentTime, AudioClip clipToPlay, AudioSource sourceToPlay)
	{
	}

	private void GenerateSongStartRandomTimes()
	{
	}

	public void MuteAudio(GorillaPressableButton pressedButton)
	{
	}
}
