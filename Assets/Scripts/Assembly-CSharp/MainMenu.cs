using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Video;

public class MainMenu : Singleton<MainMenu>
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass81_0
	{
		public Transform displayTextTransform;

		public Vector3 pointZero;

		public TweenCallback _003C_003E9__0;

		internal void _003CDisplayChangeLanguageCount_003Eb__0()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CButterflyAnimation_003Ed__101 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MainMenu _003C_003E4__this;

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
		public _003CButterflyAnimation_003Ed__101(int _003C_003E1__state)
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
	private sealed class _003CCheckforChangeLanguageButtonHelp_003Ed__73 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MainMenu _003C_003E4__this;

		private bool _003CisChangeLanguagePopup_003E5__2;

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
		public _003CCheckforChangeLanguageButtonHelp_003Ed__73(int _003C_003E1__state)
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
	private sealed class _003CDisableButtonFlash_003Ed__119 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject BtnObject;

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
		public _003CDisableButtonFlash_003Ed__119(int _003C_003E1__state)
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
	private sealed class _003CDisplayChangeLanguageCount_003Ed__81 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MainMenu _003C_003E4__this;

		private _003C_003Ec__DisplayClass81_0 _003C_003E8__1;

		private Text _003CdisplayNumber_003E5__2;

		private Vector3 _003CpointOne_003E5__3;

		private int _003Ci_003E5__4;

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
		public _003CDisplayChangeLanguageCount_003Ed__81(int _003C_003E1__state)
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
	private sealed class _003CLoadEpisodScreen_003Ed__120 : IEnumerator<object>, IEnumerator, IDisposable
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
		public _003CLoadEpisodScreen_003Ed__120(int _003C_003E1__state)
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
	private sealed class _003CLoadSoundBundle_003Ed__62 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MainMenu _003C_003E4__this;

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
		public _003CLoadSoundBundle_003Ed__62(int _003C_003E1__state)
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
	private sealed class _003CLogoAnimation_003Ed__107 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MainMenu _003C_003E4__this;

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
		public _003CLogoAnimation_003Ed__107(int _003C_003E1__state)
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
	private sealed class _003CMainscreenStart_003Ed__75 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MainMenu _003C_003E4__this;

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
		public _003CMainscreenStart_003Ed__75(int _003C_003E1__state)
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
	private sealed class _003CMoveModesButtons_003Ed__87 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MainMenu _003C_003E4__this;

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
		public _003CMoveModesButtons_003Ed__87(int _003C_003E1__state)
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
	private sealed class _003CReverseLogoAnimation_003Ed__108 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MainMenu _003C_003E4__this;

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
		public _003CReverseLogoAnimation_003Ed__108(int _003C_003E1__state)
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
	private sealed class _003CShowLanguageDownloadedScreen_003Ed__70 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MainMenu _003C_003E4__this;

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
		public _003CShowLanguageDownloadedScreen_003Ed__70(int _003C_003E1__state)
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
	private sealed class _003CStartButtonEnableDisable_003Ed__84 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MainMenu _003C_003E4__this;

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
		public _003CStartButtonEnableDisable_003Ed__84(int _003C_003E1__state)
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
	private sealed class _003CStartOfGameLaunch_003Ed__74 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MainMenu _003C_003E4__this;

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
		public _003CStartOfGameLaunch_003Ed__74(int _003C_003E1__state)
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

	public GameObject LucasRoomHelp;

	[SerializeField]
	private GameObject DragMode;

	[SerializeField]
	private GameObject MakeMode;

	[SerializeField]
	private GameObject GuessMode;

	[SerializeField]
	private GameObject PuzzleMode;

	[SerializeField]
	private GameObject RealPuzzleMode;

	[SerializeField]
	private GameObject RealPuzzleModeAudio;

	[SerializeField]
	private GameObject ShapeMode;

	[SerializeField]
	private GameObject CharacterMode;

	[SerializeField]
	private GameObject SlideMode;

	[SerializeField]
	private GameObject LeftSideButton;

	[SerializeField]
	private Animator Logo;

	[SerializeField]
	private AnimationClip ReverseLogoAnim;

	[SerializeField]
	private GameObject LogoPopup;

	[SerializeField]
	private GameObject ShowCaseBtn;

	public GameObject btn_SelectLanguage;

	public GameObject WhyItsFreeBtn;

	public GameObject wifi_button;

	public GameObject btn_LucasRoom;

	public GameObject LucasFriendBtn;

	[SerializeField]
	private GameObject ButterFlyClone;

	[SerializeField]
	private Transform ButterFlyparent;

	private GameObject leftButterfly;

	private GameObject rightButterfly;

	private GameObject topButterFly;

	public Transform settingBtn;

	public Transform GameplayModeBtn;

	[SerializeField]
	private AudioClip LogoSound;

	public bool IsSelectPreferedCalled;

	private static int RabbitCount;

	private int SessionCount;

	public static bool isGameLoadFirstTime;

	public static bool IsRabbitLoadFirstTime;

	[SerializeField]
	private GameObject Loading1;

	[SerializeField]
	private GameObject Loading2;

	[SerializeField]
	private GameObject BlackBG;

	public GameObject SettingScreenHandClick;

	public bool DoStartGame;

	private bool IsLogoLoaded;

	public bool FirstTimePuzzle;

	public GameObject UserNameLogo;

	private Vector3 IdoleAnimPLusPos;

	private Vector3 IdoleAnimMinusPos;

	[SerializeField]
	private GameObject ShapeModebutton;

	[SerializeField]
	private GameObject GameStartScreen;

	public GameObject DownloadIconLucasRoom;

	public GameObject AlertIConLucasRoom;

	public GameObject ProgressIconLucasRoom;

	private List<int> selectedgameobjectsList;

	private int counterValue;

	private int downvalue;

	private bool isManuallyCalledScreenStatus;

	private Coroutine CheckforChangeLanguageButtonHelp1;

	private int CurrentValue;

	private GridLayoutGroup gridGroup;

	private List<Transform> lstActiveButtons;

	private int buttonAnimIndexCounter;

	private List<Transform> _RemainingButtonAnimators;

	private List<Transform> _RunningButtonAnimators;

	public Transform RightButtonGroup;

	[SerializeField]
	private GameObject _light2;

	private void Awake()
	{
	}

	private void OnEditUserDetails(string newName, string Oldname)
	{
	}

	private void OnEnable()
	{
	}

	public void LucasRoomDisableForOnBoarding(bool checkStatus)
	{
	}

	public void ShopButtonSelection()
	{
	}

	public void OpenStoreEventScreen()
	{
	}

	private void ModesNAvigation(int val)
	{
	}

	private void OnLocaleChanged(Locale locale)
	{
	}

	private void SetTextForWhyFreeButton()
	{
	}

	private void DisableSelectLanguageRing()
	{
	}

	private void OnChangeUser(string UserName, bool CanPlayBG = false)
	{
	}

	[IteratorStateMachine(typeof(_003CLoadSoundBundle_003Ed__62))]
	private IEnumerator LoadSoundBundle()
	{
		return null;
	}

	private void EnableButtonClick()
	{
	}

	private void Start()
	{
	}

	public void EnableChracterIntroFlow()
	{
	}

	private void showHandAnim()
	{
	}

	private void DisableSettingScreenHandClick()
	{
	}

	public void OnScreenStatusUpdatedEventFire(bool isStatus, string screenName)
	{
	}

	[IteratorStateMachine(typeof(_003CShowLanguageDownloadedScreen_003Ed__70))]
	private IEnumerator ShowLanguageDownloadedScreen()
	{
		return null;
	}

	public bool IsShowLanguageReadyPopup()
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CCheckforChangeLanguageButtonHelp_003Ed__73))]
	private IEnumerator CheckforChangeLanguageButtonHelp(string screenName = "")
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CStartOfGameLaunch_003Ed__74))]
	private IEnumerator StartOfGameLaunch()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CMainscreenStart_003Ed__75))]
	private IEnumerator MainscreenStart()
	{
		return null;
	}

	public void OnSelectPuzzlePieceButtonUp()
	{
	}

	public void InvokePuzzleOptionLoadingCancel()
	{
	}

	public void LogoAnimationCalling()
	{
	}

	public void OnSelectLanguageButtonClickkeyboard(Transform thisGameObject)
	{
	}

	public void OnSelectLanguageOpen()
	{
	}

	[IteratorStateMachine(typeof(_003CDisplayChangeLanguageCount_003Ed__81))]
	private IEnumerator DisplayChangeLanguageCount()
	{
		return null;
	}

	public void InvokeSelectLanguageLoadingCancel()
	{
	}

	public void OnStartButtonClick()
	{
	}

	[IteratorStateMachine(typeof(_003CStartButtonEnableDisable_003Ed__84))]
	private IEnumerator StartButtonEnableDisable()
	{
		return null;
	}

	private void ResolutionDetector_OnResolutionChangedEvent(Vector2 obj)
	{
	}

	private void SetStartScreenObjectPosition()
	{
	}

	[IteratorStateMachine(typeof(_003CMoveModesButtons_003Ed__87))]
	private IEnumerator MoveModesButtons()
	{
		return null;
	}

	public void OnWhyFreeButtonClick()
	{
	}

	public void OnWhyFreeOpen()
	{
	}

	public void OnWhyFreeBtnUp()
	{
	}

	public void disablebadgeAnim()
	{
	}

	public void InvokeWhyFreeLoadingCancel()
	{
	}

	public void CheckVisibility()
	{
	}

	private void SetModesManually(int totalVisibleCount)
	{
	}

	private void ExtraButtonNAvigation(int wifiRight, int ourstoryval)
	{
	}

	public void AnimationOfMainMenu()
	{
	}

	private void VideoPlayController_OnVideoPlayCompleted(VideoPlayer obj)
	{
	}

	[IteratorStateMachine(typeof(_003CButterflyAnimation_003Ed__101))]
	private IEnumerator ButterflyAnimation()
	{
		return null;
	}

	private void CallEvent()
	{
	}

	public void CheckMainScreenBtnOnOFF()
	{
	}

	private void OnDisable()
	{
	}

	private void OnLoadUser()
	{
	}

	public void StartMusic()
	{
	}

	[IteratorStateMachine(typeof(_003CLogoAnimation_003Ed__107))]
	public IEnumerator LogoAnimation()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CReverseLogoAnimation_003Ed__108))]
	public IEnumerator ReverseLogoAnimation()
	{
		return null;
	}

	public void OnPointerDownButton(BaseEventData PointerObj)
	{
	}

	public void OnDragButtonPressed(GameObject BtnObject)
	{
	}

	public void OnMakeButtonPressed(GameObject BtnObject)
	{
	}

	public void OnGuessButtonPressed(GameObject BtnObject)
	{
	}

	public void OnJigsawButtonPressed(GameObject BtnObject)
	{
	}

	public void OnShapePuzzleButtonPressed(GameObject BtnObject)
	{
	}

	public void OnCharacterPuzzleButtonPressed(GameObject BtnObject)
	{
	}

	private void LoadCharacterEpisodScreen()
	{
	}

	public void OnSlidePuzzleButtonPressed(GameObject BtnObject)
	{
	}

	private void LoadSlideEpisodScreen()
	{
	}

	[IteratorStateMachine(typeof(_003CDisableButtonFlash_003Ed__119))]
	private IEnumerator DisableButtonFlash(GameObject BtnObject)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CLoadEpisodScreen_003Ed__120))]
	private IEnumerator LoadEpisodScreen()
	{
		return null;
	}

	public void OnRealJigsawButtonPressed(GameObject BtnObject)
	{
	}

	public void OnRealJigsawAudioButtonPressed(GameObject BtnObject)
	{
	}

	private void SpawnFirstTimePuzzle()
	{
	}

	private void LoadDragAndMatchMode()
	{
	}

	private void LoadMakeObjectMode()
	{
	}

	private void LoadGuessObjectMode()
	{
	}

	public void OnSettingsButtonDown(BaseEventData pointerobj)
	{
	}

	public void OnSettingsButtonPressed(GameObject thisGameObject)
	{
	}

	public void OnTempButtonClick()
	{
	}

	private void onSetting()
	{
	}

	public void onYoutubePressed(GameObject thisGameObject)
	{
	}

	private void onSettingForYoutube()
	{
	}

	public void onConnectionErrorButtonClick()
	{
	}

	public void onLucasFriendsBtnPressed(GameObject thisGameObject)
	{
	}

	public void OnWhyFreeButtonPressed(Transform thisGameObject)
	{
	}

	public GameObject UpdateResolution()
	{
		return null;
	}

	public void OnShowcaseButtonPressed()
	{
	}

	private void TreeButtonAnimation()
	{
	}

	public void OnButtonAnimationCompleted(Transform _currentAnimator)
	{
	}

	private void CallingRabbitBehindTree()
	{
	}

	public void characterBehindTree(GameObject characterObject, string AnimationPlaceName)
	{
	}

	public void OpenShop(string URL)
	{
	}

	public void OnShopButtonClick(Transform thisGameObject)
	{
	}

	public void MainScreenButtonsAnimtionOnEnable()
	{
	}

	public void MainScreenButtonsAnimtionOnDisable()
	{
	}

	public void OnLucasRoomReavmpButtonClick(Transform thisGameObject)
	{
	}
}
