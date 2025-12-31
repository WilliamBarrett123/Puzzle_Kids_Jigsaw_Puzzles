using UnityEngine;
using UnityEngine.UI;

public class Setting_Worksheet : MonoBehaviour
{
	private string currentActive;

	[SerializeField]
	private bool isCalledWorkSheetFromPopup;

	[SerializeField]
	private Transform tran_WorkSheet;

	[SerializeField]
	private Transform tran_ColoringPage;

	[SerializeField]
	private Transform tran_TopWorkSheet;

	[SerializeField]
	private Transform tran_TopColoringPage;

	[SerializeField]
	private Selectable sele_Coloring;

	[SerializeField]
	private Selectable sele_WorkSheet1;

	[SerializeField]
	private Selectable sele_ColorSheet1;

	[SerializeField]
	private Selectable sele_Bottom;

	private bool isDownloadRhymesBundle;

	private void Awake()
	{
	}

	private void ShowYoutubeWatchVideoScreen()
	{
	}

	private void Start()
	{
	}

	public void _OnScreenStatusUpdatedEvent(bool isStatus, string screenName)
	{
	}

	private void SelectFirstSelectableWithDelay()
	{
	}

	private void OpenCloseTabSelectionDetails(string currentScreen, bool isOpen, bool isEnableCanvas = true)
	{
	}

	public void onTopPanelButtonClick(GameObject thisGameObject)
	{
	}

	private void openAnimation()
	{
	}

	public void onWorkSheetButtonClick(GameObject thisGameObject)
	{
	}

	public void onColoringPageButtonClick(GameObject thisGameObject)
	{
	}

	public void onPintrestButtonClick(GameObject thisGameObject)
	{
	}

	private void showPintrestConformPopup()
	{
	}

	public void onDownloadButtonClick(GameObject currentButton)
	{
	}

	private void startDownloadworksheet()
	{
	}

	private void OnworksheetBundleDownloadCompletedEvent(int CurrentId, bool isSuccessfullyDownload)
	{
	}

	private void DisplayDownloadingProgressTextForRhymesBundle()
	{
	}

	private bool isCanDownloadPopup()
	{
		return false;
	}

	public void onZoomButtonClick(GameObject currentButton)
	{
	}

	public void onCloseClick(GameObject thisGameObject)
	{
	}

	private void onClose()
	{
	}
}
