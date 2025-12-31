using UnityEngine;

public class JigsawDifficultyScreen : MonoBehaviour
{
	[SerializeField]
	private Transform HideImages;

	[SerializeField]
	private Transform HideLines;

	[SerializeField]
	private Transform PiecesCount;

	[SerializeField]
	private Transform PuzzleStyle;

	[SerializeField]
	private Transform Difficulties;

	[SerializeField]
	private Transform PiecesSelectionPanel;

	[SerializeField]
	private Transform PreviewPanel;

	[SerializeField]
	private Transform BoardImage;

	[SerializeField]
	private Transform btnDontShow;

	private GameObject JigsawPuzzleParent;

	private GameObject MainGrid;

	private string oldValues;

	private void OnEnable()
	{
	}

	private void SetButtonStatus(bool isFromStart = false)
	{
	}

	public void OnImageHideToggleClick(GameObject thisGameObject)
	{
	}

	public void OnLineHideToggleClick(GameObject thisGameObject)
	{
	}

	public void OnJigsawStyleToggleClick(GameObject thisGameObject)
	{
	}

	public void OnDifficultyToggleClick(GameObject thisGameObject)
	{
	}

	public void OnPiecesCountButtonClick(GameObject thisGameObject)
	{
	}

	public void OnDontShowToggleClick(GameObject thisGameObject)
	{
	}

	public void OnPiecesNumberButtonClick(GameObject thisGameObject)
	{
	}

	public void onCloseButtonClick(GameObject thisGameObject)
	{
	}

	private void OnDisable()
	{
	}
}
