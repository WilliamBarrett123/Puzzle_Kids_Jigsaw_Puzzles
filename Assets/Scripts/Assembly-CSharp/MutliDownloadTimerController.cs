using System;
using UnityEngine;

public class MutliDownloadTimerController : Singleton<MutliDownloadTimerController>
{
	private bool isGameStart;

	private bool PauseCalled;

	private bool isTimerRunning;

	[HideInInspector]
	public bool isDownloadAssetBundleForToday;

	[HideInInspector]
	public string displayTimeRemaining;

	private DateTime lastAssetBundleDate;

	private void Start()
	{
	}

	private void StartGame()
	{
	}

	private DateTime GetCurrentDateTime()
	{
		return default(DateTime);
	}

	private void OnApplicationFocus(bool focus)
	{
	}

	private void OnApplicationPause(bool ispaused)
	{
	}

	private void CallFromPause(bool IsPaused)
	{
	}

	public void UpdateDownloadAssetBundleDate()
	{
	}

	private void ResetDownload()
	{
	}

	private void ReadStoredData()
	{
	}

	private void UpdateTimer()
	{
	}

	private void StopTimer()
	{
	}
}
