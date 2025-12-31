using System.Collections.Generic;
using UnityEngine;

public class AnimalList : Singleton<AnimalList>
{
	[SerializeField]
	public static List<string> AnimalName;

	private void Start()
	{
	}

	private void AddAnimalNameInList()
	{
	}
}
