using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class GameUIController : Singleton<GameUIController>
{
	public enum NEXTOPEN_PARENTSHARESCREEN
	{
		SettingScreen = 0,
		NativeShare = 1,
		otherScreen = 2,
		OurStoryHelp = 3
	}

	[CompilerGenerated]
	private sealed class _003COpenExternalURLAfterDelay_003Ed__37 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delay;

		public string URL;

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
		public _003COpenExternalURLAfterDelay_003Ed__37(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CSpawEpisodScreen_003Ed__32 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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
		public _003CSpawEpisodScreen_003Ed__32(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CSpawEpisodScreenBuildCharacter_003Ed__33 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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
		public _003CSpawEpisodScreenBuildCharacter_003Ed__33(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CSpawEpisodScreenBuildSlidePuzzle_003Ed__34 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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
		public _003CSpawEpisodScreenBuildSlidePuzzle_003Ed__34(int _003C_003E1__state)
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

	public Canvas UICanvas;

	public Canvas CanvasNonAutoScaler;

	public GameObject LoadingLeaves;

	public GameObject ExitToast;

	public GameObject ReportTranslationToast;

	public GameObject ChangeUserSuccessPopup;

	public bool NewOurStoryScreenAlternate;

	public GameObject MainMenu;

	public bool isNotchDevice;

	public float NotchDifference;

	public bool BothSideNotch;

	public static bool allowLucasAdjust;

	public static int JigsawLevelCount;

	public NEXTOPEN_PARENTSHARESCREEN NextOpen_ParentShareScreen;

	public string currentSelectedCategory;

	public string SelectedAWSCategory;

	public string myEventName;

	public string deeplinkURL;

	public static bool isDragObject;

	public static int pointerId;

	public static ConstantData.BackgroundColor ModeEndBackgroundColor;

	public static bool isSpeechAvailable => false;

	public static bool TallScreenSize => false;

	public static bool IsOurstoryVideoEnable => false;

	public static bool IsFullContentOurStory => false;

	public static bool IsInspringTextAvailable => false;

	public static bool IsMessageForAdultsEnable => false;

	public static bool IsShortStoryContent => false;

	public static bool IsMainScreenOurStoryActive => false;

	private void Awake()
	{
	}

	private void onDeepLinkActivated(string url)
	{
	}

	private void OnEnable()
	{
	}

	public void ShowLeaves()
	{
	}

	public void EnableMainMenu()
	{
	}

	public static float FloatParseHandle(string str)
	{
		return 0f;
	}

	[IteratorStateMachine(typeof(_003CSpawEpisodScreen_003Ed__32))]
	public IEnumerator SpawEpisodScreen()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CSpawEpisodScreenBuildCharacter_003Ed__33))]
	public IEnumerator SpawEpisodScreenBuildCharacter()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CSpawEpisodScreenBuildSlidePuzzle_003Ed__34))]
	public IEnumerator SpawEpisodScreenBuildSlidePuzzle()
	{
		return null;
	}

	public void DisableMainMenu()
	{
	}

	public void OnSuccessUserChange()
	{
	}

	[IteratorStateMachine(typeof(_003COpenExternalURLAfterDelay_003Ed__37))]
	public IEnumerator OpenExternalURLAfterDelay(string URL, float delay = 0f)
	{
		return null;
	}

	public void Object_Scale_Animation(Transform thisTransform, float SetDelay = 0f)
	{
	}

	public void Object_Scale_Animation_New(Transform thisTransform, float SetDelay = 0f)
	{
	}

	public void Popup_Open_Delay(Transform thisTransform, float SetDelay = 0.5f, Action<bool> callback = null)
	{
	}

	public void Object_Scale_AnimationSetting(Transform thisTransform, float SetDelay = 0f)
	{
	}

	public List<string> StringToListConvert(string str, char seperator, bool removeDuplicate = false)
	{
		return null;
	}

	public string ListToStringConvert(List<string> lstNew, char seperator, bool removeDuplicate = false)
	{
		return null;
	}

	public static bool InspireTextBottom()
	{
		return false;
	}

	public static bool IsHindiLikeLanguage()
	{
		return false;
	}
}
