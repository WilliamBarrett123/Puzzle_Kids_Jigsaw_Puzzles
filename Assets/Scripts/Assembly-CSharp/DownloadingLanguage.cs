using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class DownloadingLanguage : MonoBehaviour
{
	public static DownloadingLanguage Instance;

	public Text downloadingProgress;

	public Text downloadingContent;

	public GameObject closeButton;

	private string SelectedLanguage;

	private Font requiredFont;

	private bool IsEventInvoke;

	private bool IscloseDuetoInterntet;

	private bool IsDownloadingStart;

	private string folderName;

	private bool isShowError;

	public static event Action OnCloseBtnEnglishSet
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

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	public bool isEnableClose()
	{
		return false;
	}

	private void AssetDownloadProgress(AssetInfo _AssetInfo)
	{
	}

	private void ChangeDownloadingText()
	{
	}

	public void AutoCloseScreen()
	{
	}

	public void WaitLanguagePackDownloadScreen()
	{
	}

	private void ShowContinueInEnglish()
	{
	}

	private void OnDownloadedAssetBundle(AssetInfo _AssetInfo)
	{
	}

	public bool OnBackButton()
	{
		return false;
	}

	private void OnDisable()
	{
	}

	private void RemoveSelectLangugaePopup()
	{
	}

	private void CallIntialHelp()
	{
	}

	private void EnableCloseButton()
	{
	}

	public void OnCloseButtonPressed(GameObject thisGameObject)
	{
	}

	public void OnCloseResponce()
	{
	}
}
