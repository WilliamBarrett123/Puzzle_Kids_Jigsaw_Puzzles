using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class LocalReviewText_UGUI : MonoBehaviour
{
	private Font defaultFont;

	[SerializeField]
	private string txtID;

	[SerializeField]
	private string otherLanguageID;

	private Text thisText;

	private void Awake()
	{
	}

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
