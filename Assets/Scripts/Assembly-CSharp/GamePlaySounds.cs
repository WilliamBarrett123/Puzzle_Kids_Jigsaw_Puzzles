using System.Collections.Generic;
using UnityEngine;

public class GamePlaySounds : Singleton<GamePlaySounds>
{
	private static int correctMotivationIndex;

	[HideInInspector]
	public List<string> lstCorrectMotivations;

	private void OnEnable()
	{
	}

	public void PlayCorrectMotivationSound()
	{
	}
}
