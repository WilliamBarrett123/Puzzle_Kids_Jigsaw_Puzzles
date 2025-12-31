using UnityEngine;

public class FontInceaseInHindi : MonoBehaviour
{
	[SerializeField]
	private int HindiWidth;

	[SerializeField]
	private int OtherWidth;

	private RectTransform thisRectTransform;

	private Vector2 localSizeDelta;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnLocaleChanged(Locale locale)
	{
	}
}
