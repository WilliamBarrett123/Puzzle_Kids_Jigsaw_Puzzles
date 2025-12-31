using System.Collections.Generic;
using UnityEngine;

public class ScreenManager : MonoBehaviour
{
	public static ScreenManager Instance;

	public int CompletionCount;

	public int LucasSpecialScreenCounter;

	public List<int> SpecialScreenList;

	private List<string> ScreenNamesforGame;

	private GameObject SpecialScreen;

	private void Awake()
	{
	}

	public bool isNextScreenSpecialScreen()
	{
		return false;
	}

	public void SpawnSpecialScreen(Transform _parent)
	{
	}

	public void OnCloseButtonPressed()
	{
	}

	public bool checkPreiousScreen()
	{
		return false;
	}

	public void DestroyPreviousScreens()
	{
	}

	public bool WasLucasDancing()
	{
		return false;
	}
}
