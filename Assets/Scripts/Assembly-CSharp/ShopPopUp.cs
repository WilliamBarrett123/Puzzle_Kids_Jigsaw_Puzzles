using System;
using UnityEngine;
using UnityEngine.UI;

public class ShopPopUp : MonoBehaviour
{
	private string SelectedGame;

	public static ShopPopUp Instance;

	[SerializeField]
	private Selectable _babyPhone2;

	[SerializeField]
	private Selectable _btnLearnTotal;

	[SerializeField]
	private Selectable __btn_ShopBook;

	[SerializeField]
	private GameObject WoodenToyPage2;

	[SerializeField]
	private GameObject TopPanel;

	private bool IsToyAvailable;

	public bool isMainScreen;

	[SerializeField]
	private GameObject Coomon_Text;

	[SerializeField]
	private GameObject Wooden_Text;

	[SerializeField]
	private RectTransform GamesPage1;

	[SerializeField]
	private RectTransform LucasFriend;

	[SerializeField]
	private GameObject _BabyGames;

	[SerializeField]
	private GameObject _shopText1;

	[SerializeField]
	private GameObject _shopText2;

	private string CurrentVideoName;

	private string CurrentToyName;

	[SerializeField]
	private GameObject ShopContent;

	[SerializeField]
	private GameObject YoutubeContent;

	[SerializeField]
	private GameObject AppsContent;

	[SerializeField]
	private GameObject WoodenToyContent;

	[SerializeField]
	private Transform ButtonApps;

	[SerializeField]
	private Transform ButtonYoutube;

	[SerializeField]
	private Transform ButtonShop;

	[SerializeField]
	private Transform ButtonWoodenToys;

	private bool isFirstTime;

	private bool AllowInput;

	public string WoodenToysURLLink => null;

	public void onGameIconButtonClick(GameObject thisGameObject)
	{
	}

	private void WillOpenParentSectionPopUpOrNot(GameObject currentGameObject)
	{
	}

	public void OpenApplication()
	{
	}

	public void OnShopButtonClick(Transform thisGameObject)
	{
	}

	public void OnItemsButtonClick(Transform thisGameObject)
	{
	}

	private string GetUrlOfTheItem(string itemName)
	{
		return null;
	}

	public void OnToysButtonClick(Transform thisGameObject)
	{
	}

	public void OnVideosButtonClick(Transform thisGameObject)
	{
	}

	public void YoutubeVideoLink()
	{
	}

	public void OnVisitButtonClick(GameObject thisGameObject)
	{
	}

	private void OnEnable()
	{
	}

	private void ResolutionDetector_OnResolutionChangedEvent(Vector2 obj)
	{
	}

	private void FixPagesContents(Locale locale)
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

	public void OnBtnCloseClick(GameObject thisgameobject)
	{
	}

	public void HeaderButtonClick(Transform transform)
	{
	}

	private void AdjustBottomPanelContent(Transform transform)
	{
	}

	private void AdjustTopPanel(Transform transform)
	{
	}

	private void FadeWoodenToys()
	{
	}

	public void ScaleAnimation(Transform thisTransform, Action<bool> callback = null)
	{
	}
}
