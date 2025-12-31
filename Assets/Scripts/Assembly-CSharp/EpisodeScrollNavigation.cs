using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EpisodeScrollNavigation : MonoBehaviour
{
	public static EpisodeScrollNavigation Instance;

	[SerializeField]
	private List<Selectable> selectables;

	[SerializeField]
	private ScrollRect ScrollContainer;

	public int totalVerticalColumn;

	private int PreviousSelectableIndex;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void fillData()
	{
	}

	private void Update()
	{
	}

	private void HandleHotKeySelect(int Direction)
	{
	}

	private void SelectFirstSelectable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnApplicationPause(bool pauseStatus)
	{
	}
}
