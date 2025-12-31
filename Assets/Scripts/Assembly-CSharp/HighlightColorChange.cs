using UnityEngine;

public class HighlightColorChange : MonoBehaviour
{
	public static HighlightColorChange Instance;

	[SerializeField]
	private Color defaultColor;

	[SerializeField]
	private Color SettingColor;

	[SerializeField]
	private Color SettingColor_New;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	public void OnScreenStatusUpdatedEventFire(bool isStatus, string screenName)
	{
	}
}
