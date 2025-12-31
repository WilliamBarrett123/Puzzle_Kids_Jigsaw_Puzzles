using System.Xml.Linq;
using UnityEngine;
using UnityEngine.UI;

public class StickerScreen : MonoBehaviour
{
	public string DefaultButtonOpen;

	public GameObject BtnContainer;

	public GameObject ScreenContainer;

	public GameObject ScreenDotContainer;

	public static string selectedButton;

	private GameObject _SelectedScreen;

	private GameObject _SelectedScreenDotObj;

	private XElement[] StickerArray;

	private XElement[] ToyArray;

	private XElement[] StampArray;

	public static StickerScreen instance;

	[SerializeField]
	private ScrollRect _scrollrect;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void ResolutionDetector_OnResolutionChangedEvent(Vector2 obj)
	{
	}

	private void OnDisable()
	{
	}

	private void Start()
	{
	}

	public void onCloseButtonClick()
	{
	}

	public void onCategoryButtonClick(GameObject Btn)
	{
	}

	private void showOrHideStickerCategory(string btnName)
	{
	}

	public void HandleSwipe(Vector2 value)
	{
	}

	public void OnSwipe(float scrollXValue)
	{
	}

	public int MapValue(float value, float maxNew)
	{
		return 0;
	}

	private void DisableDotScreen(Transform dotObject, bool Value = false)
	{
	}
}
