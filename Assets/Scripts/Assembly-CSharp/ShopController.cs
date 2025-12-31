using System.Collections.Generic;
using UnityEngine;

public class ShopController : MonoBehaviour
{
	public static ShopController Instance;

	private List<shopData> lstShopData;

	public int CurrentAppLaunchForShop;

	public int ShopOpenCount;

	public bool IsAlreadyShow;

	public static bool IsValidCountryForShop;

	public static bool IsValidCountryForNativeReview;

	public string detectedCountryCode;

	public static string getLanguageCodeValue;

	public string CountryCode;

	private List<int> lstWayToSupport;

	public string ShopURLBook => null;

	public string ShopURL => null;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	public int ShopCount()
	{
		return 0;
	}

	public string getUrlByID(int id = 1)
	{
		return null;
	}

	public static void OpenExternalURL(string url)
	{
	}
}
