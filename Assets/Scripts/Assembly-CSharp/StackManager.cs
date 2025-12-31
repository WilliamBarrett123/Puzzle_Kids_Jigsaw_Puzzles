using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class StackManager : Singleton<StackManager>
{
	[SerializeField]
	private GameObject CharacterIntro;

	public Stack<GameObject> GameWindowStack;

	public PrespawedScreen[] prespawedScreens;

	public bool IsCloseUsingSlider;

	public GameObject canvas;

	private bool isInToastMode;

	public bool isCommonPopup;

	[SerializeField]
	public GameObject onBoardingScreen;

	public bool isConnectionErrorPopup;

	public static event Action<bool, string> OnScreenStatusUpdatedEvent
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

	public void CommonPopUp()
	{
	}

	public bool isPackageInstalled(string packageName)
	{
		return false;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Start()
	{
	}

	private void Awake()
	{
	}

	private void OnBackButtonPressedEvent()
	{
	}

	public void EventFireForScreenChange()
	{
	}

	public GameObject PopScreeen()
	{
		return null;
	}

	public void OpenRateUS()
	{
	}

	public GameObject PeekScreen()
	{
		return null;
	}

	public void PushScreen(GameObject PushObject)
	{
	}

	public string GetPeekScreenName()
	{
		return null;
	}

	public GameObject SpawnUIScreen(string _screenName, bool doRequireLoading = false, bool setUIParent = true, bool WithOutCanvasAutoScaler = false)
	{
		return null;
	}

	public GameObject SpawnUIScreen(string _screenName, bool doRequireLoading, float loadTime, bool setUIParent = true, bool WithOutCanvasAutoScaler = false)
	{
		return null;
	}

	public GameObject SpawnPrefabFromResources(string path, bool SpawnIfDuplicate = false)
	{
		return null;
	}

	public void OnBackButtonPressed(bool ignoreTouch = false)
	{
	}

	public void ReleaseAllMemeory()
	{
	}

	private void LoadMainMenuFromGameplay()
	{
	}

	private void ShowExitToast()
	{
	}

	private void DisableExitToast()
	{
	}

	public void ShowReportTranslationToast(bool isNetworkError = false)
	{
	}

	private void DisableReportTranslationToast()
	{
	}
}
