using UnityEngine;

public class KeyboardNavigationController : Singleton<KeyboardNavigationController>
{
	public static bool isKeyBoardNavigation;

	public bool isKeyBoardHelpShowingOnLaunch;

	[SerializeField]
	private GameObject HighlightImage;

	[SerializeField]
	private Transform canvas;

	private Quaternion quaternionZero;

	[HideInInspector]
	public KeyCode ChromReturn;

	public GameObject EventSystem;

	[SerializeField]
	private Texture2D defaultCursor;

	[SerializeField]
	private Texture2D clickCursor;

	[SerializeField]
	public GameObject wifiObject;

	private bool storelastStatus;

	private void OnEnable()
	{
	}

	private void CheckInternetConnection()
	{
	}

	private void DisableWifiButton()
	{
	}

	private void OnDisable()
	{
	}

	public void updateSendNavigationEventsFlag(bool val)
	{
	}

	private void Start()
	{
	}

	public bool isChromeBook()
	{
		return false;
	}

	public void SetHighlightImageForSelectedUI(GameObject SelectedObject, bool _isCallFromSetting = false, bool _isCallFromGameplayBtn = false)
	{
	}

	private void SetImageRectForHover(RectTransform HighlightImageRect, GameObject SelectedObject, bool _isCallFromSetting = false, bool _isCallFromGameplayBtn = false)
	{
	}

	public void ResetHighlightImageProperties()
	{
	}

	private void setDefaultCursor()
	{
	}

	private void setClickCursor()
	{
	}
}
