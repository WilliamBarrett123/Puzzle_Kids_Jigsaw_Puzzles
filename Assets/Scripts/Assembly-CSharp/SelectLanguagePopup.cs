using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectLanguagePopup : MonoBehaviour
{
	[SerializeField]
	private Transform Content_Filtered;

	[SerializeField]
	private Transform Content_All;

	[SerializeField]
	private Transform btnContinue;

	[SerializeField]
	private Transform btnOtherLang;

	[SerializeField]
	private Transform btnEnglishLang;

	[SerializeField]
	private Transform ScrollContent;

	[SerializeField]
	private Transform ScrollParent;

	[SerializeField]
	private Transform CloneObject;

	[SerializeField]
	private Transform btn_close;

	[SerializeField]
	private Color selectedMainColor;

	[SerializeField]
	private Color SelectedSubColor;

	[SerializeField]
	private Color defaultMainColor;

	[SerializeField]
	private Color defaultSubColor;

	private string DeviceLanguage;

	public Text Title;

	public Text title_filtered;

	public Text title_All;

	public bool isIndianLangugae;

	private string detectedRegion;

	public Font defaultFont;

	[SerializeField]
	private GameObject translationFeedback;

	public float fadeDuration;

	private List<Locale> _currentRegionData;

	private List<Locale> _nonRegionData;

	private string otherSelectedCode;

	private bool isOtherSelected;

	private Transform selectedItemForScroll;

	[SerializeField]
	private GameObject topShadow;

	[SerializeField]
	private GameObject bottomShadow;

	private void OnEnable()
	{
	}

	private void Start()
	{
	}

	private void updateCanvas()
	{
	}

	private void ResolutionDetector_OnResolutionChangedEvent(Vector2 obj)
	{
	}

	private void UpdateLayout()
	{
	}

	private void UpdateLanguagePoPUpUI()
	{
	}

	private void FillLanguagesButtons()
	{
	}

	private void EnableLayoutAfterDelay()
	{
	}

	private void GenerateLanguageBlock(Locale currentLC, Transform parent)
	{
	}

	private void SetSelectedItem(string TappedItemCode, bool isFromStart = false)
	{
	}

	private void SetTextColor(bool isSelected, Transform currentItem)
	{
	}

	private void ScrollToSelectedItem()
	{
	}

	public void OnButtonEnglishLangClick(Transform thisTransform)
	{
	}

	public void OnButtonOtherLangClick(Transform thisTransform)
	{
	}

	public void OnButtonLanguageItemClick(Transform thisTransform)
	{
	}

	public void OnContinueButtonClick(Transform thisObjest)
	{
	}

	public void OnBackButton()
	{
	}

	public void OnBackbuttonClicked(Transform PressedButton)
	{
	}

	public void OnScrollValueChanged(Vector2 value)
	{
	}

	private void OnClose()
	{
	}

	private void OnCloseBtnEnglishSet()
	{
	}

	private void OnLocaleChanged(Locale locale)
	{
	}

	private void OnDisable()
	{
	}

	private void OnDownloadedAssetBundle(AssetInfo _AssetInfo)
	{
	}

	public void onTranslationFeedbackButtonClicked(Transform thisTransform)
	{
	}

	private void SetKeyboardNavigations()
	{
	}

	private void AddIntoSelectableList(GameObject selectableGameobject, bool IsAddInDefault = false)
	{
	}

	private void SetButtonNavigationsDirections(Transform TempTransform)
	{
	}
}
