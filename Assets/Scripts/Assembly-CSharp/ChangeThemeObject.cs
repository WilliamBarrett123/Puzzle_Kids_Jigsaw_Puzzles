using UnityEngine;

public class ChangeThemeObject : MonoBehaviour
{
	public static ChangeThemeObject Instance;

	[SerializeField]
	private GameObject leftThemeObject;

	[SerializeField]
	private GameObject RightThemeObject;

	[SerializeField]
	private Sprite spriteObject;

	private void Awake()
	{
	}

	public void UpdateObjects()
	{
	}
}
