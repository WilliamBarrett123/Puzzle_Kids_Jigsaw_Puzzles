using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class ArabicLanguageController : MonoBehaviour
{
	public static ArabicLanguageController Instance;

	public bool IsArabicLanguage;

	private string localizenum;

	public static event Action LanguageChange
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event Action EnglishToArabic
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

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

	public string NumberConvertToArabic(string number, string languageLocale = "", bool iswrappingfixrequired = false)
	{
		return null;
	}

	public string EnLetter(string number)
	{
		return null;
	}

	public string GetEnglishNumber(Transform Obj)
	{
		return null;
	}

	public string ConvertArabicNumberToEnglishNumber(string text, Transform TextObj = null)
	{
		return null;
	}

	public void SetTablenamelocalization(Text setText, string locale)
	{
	}

	private void OnGUI()
	{
	}
}
