using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class LocaleText_uGUI : MonoBehaviour
{
	private Font defaultFont;

	public string txtID;

	private Text thisText;

	public bool isUpdateFont;

	public bool englishText;

	public bool iswrappingfixrequired;

	public bool ispersianEncrypted;

	public float delayedLoad;

	public bool forceToUpper;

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

	private void stringconversion()
	{
	}
}
