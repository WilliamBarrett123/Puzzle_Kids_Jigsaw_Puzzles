using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VisibleMode : MonoBehaviour
{
	public Toggle GamePlayMode1;

	public Toggle GamePlayMode2;

	public Toggle GamePlayMode3;

	public Toggle GamePlayMode4;

	public Toggle GamePlayMode5;

	public Toggle GamePlayMode6;

	public Toggle GamePlayMode7;

	public Toggle GamePlayMode8;

	public Toggle GamePlayMode9;

	[SerializeField]
	private GameObject OkButton;

	private int countOffSwitch;

	private string modeName;

	private List<string> listOfModeWhichIsOff;

	private void Start()
	{
	}

	private void OnDisable()
	{
	}

	public void GamePlayMode1Visible(Toggle Status)
	{
	}

	public void GamePlayMode2Visible(Toggle Status)
	{
	}

	public void GamePlayMode3Visible(Toggle Status)
	{
	}

	public void GamePlayMode4Visible(Toggle Status)
	{
	}

	public void GamePlayMode5Visible(Toggle Status)
	{
	}

	public void GamePlayMode6Visible(Toggle Status)
	{
	}

	public void GamePlayMode7Visible(Toggle Status)
	{
	}

	public void GamePlayMode8Visible(Toggle Status)
	{
	}

	public void GamePlayMode9Visible(Toggle Status)
	{
	}

	public void OnCloseButtonPressed(GameObject thisGameObject)
	{
	}

	private void ToggleIsOff(string modeName)
	{
	}

	private void IntreactAllToggle()
	{
	}
}
