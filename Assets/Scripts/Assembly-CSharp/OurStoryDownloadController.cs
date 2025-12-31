using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class OurStoryDownloadController : Singleton<OurStoryDownloadController>
{
	[HideInInspector]
	public string videopath;

	private string bundleName;

	private string youTubeURL;

	public static event Action<bool> OnVideoDownloadCompleted
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void Start()
	{
	}

	public void StartVideoDownloading()
	{
	}

	private void OnDownloadedAssetBundle(AssetInfo _AssetInfo)
	{
	}

	public bool isVideoDownloadAtPath()
	{
		return false;
	}

	public bool isVideoDownloadAtPathForShare()
	{
		return false;
	}

	public void getYoutubeLink()
	{
	}

	private void openLink()
	{
	}
}
