using System.Xml.Linq;
using UnityEngine;

public class ReportcardData : Singleton<ReportcardData>
{
	private XElement[] PuzzleArray;

	private GameObject HelpObject;

	private GameObject DeleteButton1;

	[SerializeField]
	private GameObject UsernameText;

	[SerializeField]
	private GameObject PuzzleContent;

	[SerializeField]
	private GameObject NoReport;

	[SerializeField]
	private GameObject ClonePuzzleRowData;

	private Sprite MainImageRef;

	[SerializeField]
	private GameObject HeaderPanel;

	[SerializeField]
	private GameObject btn_Share;

	[SerializeField]
	private GameObject BackButton;

	[SerializeField]
	private GameObject DeleteReport;

	[SerializeField]
	private GameObject DeleteButton;

	private void OnEnable()
	{
	}

	private void Start()
	{
	}

	private void ResolutionDetector_OnResolutionChangedEvent(Vector2 obj)
	{
	}

	private void SetReportcardData()
	{
	}

	public void OnBackBtnPressed()
	{
	}

	public void onShareButtonClick(GameObject thisGameObject)
	{
	}

	public void OnDeleteAllReport()
	{
	}

	public void DeleteReportCardData()
	{
	}

	private void Update()
	{
	}

	private void OnDisable()
	{
	}

	private void AddSelectableInListForNavigation()
	{
	}

	private void AddIntoSelectableList(GameObject selectableGameobject, bool isAddIntoDefaultlist = false)
	{
	}
}
