using UnityEngine;

public class ObjectThemeData : MonoBehaviour
{
	public bool Regular_isActive;

	public bool other_theme_isActive;

	public bool LucasRoomHalloween_isActive;

	public bool LucasRoomChristmas_isActive;

	public bool WinterThemeIsActive;

	public bool SpringThemeIsActive;

	public bool EasterThemeIsActive;

	[SerializeField]
	private bool UpdateThemePosition;

	[SerializeField]
	private Vector2 New_position;

	private void OnEnable()
	{
	}
}
