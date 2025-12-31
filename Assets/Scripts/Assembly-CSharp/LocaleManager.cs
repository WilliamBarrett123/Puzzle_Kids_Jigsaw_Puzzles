using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.UI;

public class LocaleManager : MonoBehaviour
{
	[HideInInspector]
	public static LocaleManager Instance;

	[HideInInspector]
	public List<Locale> locales;

	public static bool isBothlanguageSelected;

	[HideInInspector]
	public XDocument xDocLocale;

	[HideInInspector]
	public Locale currentLocale;

	[SerializeField]
	public List<InGameFont> InGameFonts;

	public static string DeviceSystemLanguage;

	[HideInInspector]
	public Dictionary<string, string> xDocLocaleDic;

	private string Prelocale;

	private string systemLocale;

	public static event Action<Locale> OnLocaleChangedEvent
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

	public Locale GetCurrentLocale()
	{
		return null;
	}

	private void Start()
	{
	}

	private void SpawnLanguageButtonForDebugBuild()
	{
	}

	public void ChangeLocale(string languageCode)
	{
	}

	private void CreateLocaleList()
	{
	}

	public string GetSystemLanguageCode(bool isIgnoreHindi = false)
	{
		return null;
	}

	private void OnDisable()
	{
	}

	public Locale GetLocaleFromCode(string languageCode)
	{
		return null;
	}

	public Locale GetLocaleFromName(string languageName)
	{
		return null;
	}

	public void InitLocale(Locale locale)
	{
	}

	public string GetTextFromID(string _txtID)
	{
		return null;
	}

	public string GetTextFromIDByLocaleCode(string _txtID, string localeCode)
	{
		return null;
	}

	public void ChangeFontForText(Text txtComponent, string LANCode = "", bool isnepalitohindi = false)
	{
	}

	public void ChangeFontForText_1(Text txtComponent, bool isSystemFont = false, bool isnepalitohindi = false)
	{
	}

	public Font GetFontFromLocale(string locale)
	{
		return null;
	}

	public string GetFormattedTextFromID(string _txtID, TextFormation formation)
	{
		return null;
	}

	public string GetIDFromText(string _text)
	{
		return null;
	}

	public static string GetAssetBundleNameFromCountryCode(string countryCode)
	{
		return null;
	}
}
