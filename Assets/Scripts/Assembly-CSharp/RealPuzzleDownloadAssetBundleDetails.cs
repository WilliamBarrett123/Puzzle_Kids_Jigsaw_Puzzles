using System;

[Serializable]
public class RealPuzzleDownloadAssetBundleDetails
{
	public int Bundle_Id;

	public string BundleName;

	public string DisplayBundleName;

	public int TotalBundleImageCount;

	public bool isBundleDownloaded;

	public bool isStartBundleDownload;

	public bool isS3BundleDownloaded;

	public string NewBundleName;

	public string XMlElementName;

	public string GetCategoryName => null;

	public string GetPackName => null;

	public RealPuzzleDownloadAssetBundleDetails(int _id, string _bundleName, string _displayBundleName, int _totalBundleImages, int _displayCount, string _NewBundleName, string _XMlElementName, bool _isBundleNewAvaiable = true, bool _isBundleDownload = false)
	{
	}
}
