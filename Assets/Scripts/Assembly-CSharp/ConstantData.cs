using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class ConstantData : Singleton<ConstantData>
{
	public enum SCREENTOOPEN
	{
		SettingScreen = 0,
		MoreApps = 1,
		WhyItsFree = 2,
		RealImageAudioBundle = 3,
		RealImageBundle = 4,
		OurStoryHelp = 5,
		SelectLangugage = 6,
		Gameplay = 7,
		ShopScreen = 8,
		Home = 9,
		HomeYoutube = 10,
		JigsawImageBundle = 11,
		PlayStore = 12,
		AmazonStore = 13,
		UserSelect = 14,
		ShopStore = 15,
		ShopStoreBook = 16,
		HomeYoutubeVideo = 17,
		ShapePuzzleBundle = 18,
		CharacterPuzzleBundle = 19,
		SlidePuzzleBundle = 20,
		WoodenToyStore = 21,
		AboutUsReview = 22
	}

	public enum BackgroundColor
	{
		none = 0,
		blue = 1,
		green = 2,
		red = 3,
		purple = 4,
		pink = 5
	}

	public struct BackgroundColorSet
	{
		public string background;

		public string shadow;

		public string ray;

		public BackgroundColorSet(string bg, string sh, string ry)
		{
			background = null;
			shadow = null;
			ray = null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CPostUserFeedback_003Ed__79 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string feedback;

		public string language;

		private UnityWebRequest _003Cwww_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CPostUserFeedback_003Ed__79(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	public static bool isNotchDevice;

	public static int MainScreenCounter;

	public static Themes ActiveTheme;

	public static bool isAmazonStoreSubmission;

	public static string currentPlateform;

	public static bool isRandomSequencePiece;

	public static bool isMagneticEffect;

	public static string puzzleStyle;

	public static bool IsSessionCountUpdated;

	public static bool isSelectFromPlayMode;

	public static bool isRotateOnTap;

	public static bool isHideImg;

	public static bool isDontShowJigsawSetting;

	public static bool isZoom;

	public static bool isHideLines;

	public static bool isReportGenerate;

	public static bool isShapePuzzle;

	public static bool isJigsawPuzzle;

	public static bool isLucasRoom;

	public static bool isLucasRoomOpened;

	public static bool isMoreApps;

	public static bool isOurStory;

	public static bool isShopIcon;

	public static bool isYouTube;

	public static bool isShowTimer;

	public static bool isDragModeVisible;

	public static bool isMatchModeVisible;

	public static bool isGuessModeVisible;

	public static bool isJigsawModeVisible;

	public static bool isRealJigsawModeVisible;

	public static bool isRealJigsawAudioModeVisible;

	public static bool isShapePuzzleModeVisible;

	public static bool isCharacterPuzzleModeVisible;

	public static bool isSlidePuzzleModeVisible;

	public static bool isGiftBoxPressed;

	public static bool isShareKidsPopupOn;

	public static bool isShowJigsawSetting;

	public static bool isOldImageUpdateEvent;

	public string PuzzleName;

	public int RealPuzzleIndex;

	public int CharacterPuzzleIndex;

	public int SlidePuzzleIndex;

	public static string PuzzleType;

	public static string RATE_US;

	public static int LaunchCount;

	public static bool IsChangeUserCalled;

	public static bool ISNewUserGenerate;

	public static string GummyParadiseClick;

	public static string FruitBlastClick;

	public static string PastryPopClick;

	public static string JigsawPuzzleClick;

	public static string NumberAndTracingURL;

	public static string SpellKidsURL;

	public static string BabyPhoneURL;

	public static string MultiplicationURL;

	public static string AbcKidsURL;

	public static string NumberKids;

	public static string ColorAndShapeURL;

	public static string PuzzleKidsURL;

	public static int NativePopupHours;

	public static int TotalRealPuzzleAssetBundleCount;

	public static int TotalRealPuzzleAudioAssetBundleCount;

	public static bool isLucasRoomSwitchanimation;

	public static bool _SwitchPositionLucasRoom;

	public static bool IsAboutScreen;

	public string ShopUrlToRedirect;

	public static ClickedItemInfo oblClickedItemInfo;

	public static SCREENTOOPEN _ScreenToOpen;

	public static SCREENTOOPEN _PreEpisodeOpenFor;

	private DateTime currentDate;

	public static float hintHelpDuration;

	private static string _streamingAssetsPath;

	private static readonly Dictionary<BackgroundColor, List<int>> colorTypeMaps;

	private static Dictionary<BackgroundColor, BackgroundColorSet> colorHexCodes;

	public static float LoadingTimeForOpenEpisodeScreen;

	public static float storageReuiredLucasGarden;

	public static float storageReuiredModeBundle;

	public static string CurrentGameLocaleCode => null;

	public static string StreamingAssetsPath => null;

	public static bool GetRandomBoolean => false;

	public static bool IsToyModuleEnable => false;

	public static bool WoodenToyButtonVisibility => false;

	public static string GetCurrentDisplayTime => null;

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	public bool Is5daysForNativePopup()
	{
		return false;
	}

	private DateTime GetCurrentDateTime()
	{
		return default(DateTime);
	}

	private void OnDisable()
	{
	}

	private void OnLoadUser()
	{
	}

	public void postuserfeedback(string feedback, string language)
	{
	}

	[IteratorStateMachine(typeof(_003CPostUserFeedback_003Ed__79))]
	public IEnumerator PostUserFeedback(string feedback, string language)
	{
		return null;
	}

	private bool OnCheckPrefsValue(string PrefsName)
	{
		return false;
	}

	public void ToggleMainScreenStatus()
	{
	}

	private void CheckToggleStatus()
	{
	}

	public bool SaveHIdeImageToggleData(Toggle Status, string PrefsName, bool SetVar)
	{
		return false;
	}

	public bool SaveToggleData(Toggle Status, string PrefsName, bool SetVar)
	{
		return false;
	}

	public static List<string> StringToListConvert(string str, char seperator)
	{
		return null;
	}

	public static string ListToStringConvert(List<string> lstNew, char seperator)
	{
		return null;
	}

	public static Color32 hexToColor(string hex, byte alpha = byte.MaxValue)
	{
		return default(Color32);
	}

	public static string colorToHex(Color32 color, bool includeAlpha = false)
	{
		return null;
	}

	public static List<string> GetMaterialName(string hexColorCode)
	{
		return null;
	}

	public static BackgroundColor GetBackgroundColorTypeOfAnimal(int index)
	{
		return default(BackgroundColor);
	}

	public static BackgroundColorSet GetBackgroundColor(BackgroundColor colorName)
	{
		return default(BackgroundColorSet);
	}

	public static string GetCategoryNameFromAssetBundleName(string bundleName)
	{
		return null;
	}

	public static bool ISRunningLowMemory(float requiredSpace)
	{
		return false;
	}
}
