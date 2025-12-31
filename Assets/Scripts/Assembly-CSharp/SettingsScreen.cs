using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class SettingsScreen : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CStart_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SettingsScreen _003C_003E4__this;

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
		public _003CStart_003Ed__16(int _003C_003E1__state)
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

	public static SettingsScreen Instance;

	[SerializeField]
	private Toggle MusicBtn;

	[SerializeField]
	private Toggle SoundBtn;

	[SerializeField]
	private Toggle GenerateReport;

	[SerializeField]
	private Toggle ShowModeHint;

	[SerializeField]
	private Toggle ShowCharacterIntroatStart;

	private bool rateClicked;

	private bool IsInitalize;

	private GameObject MultiUserBtn;

	private string systemLanguage;

	[SerializeField]
	private Text textSelectLangTitle;

	[SerializeField]
	private Text textSelectLangTitleOther;

	[SerializeField]
	private Text textCurrentLang;

	[SerializeField]
	private GameObject Mother;

	[SerializeField]
	private GameObject Father;

	public Font otherLangFont;

	private string NativeShareAppName;

	private string url;

	private void Awake()
	{
	}

	[IteratorStateMachine(typeof(_003CStart_003Ed__16))]
	private IEnumerator Start()
	{
		return null;
	}

	private void EnableISIntitalize()
	{
	}

	private void ResetAllToggleBtnOnLaunch()
	{
	}

	private void CheckCurrentStudentName()
	{
	}

	private void OnEnable()
	{
	}

	private void SetLanguageTexts()
	{
	}

	private void OnUserChange(string obj, bool CanPlayBG)
	{
	}

	private void ResolutionDetector_OnResolutionChangedEvent(Vector2 obj)
	{
	}

	private void OnDisable()
	{
	}

	private void OnEditUserDetails(string newName, string Oldname)
	{
	}

	private void OnLoadUser()
	{
	}

	private void onLanguageChange(Locale locale)
	{
	}

	public void OnSelectlanguageBtn()
	{
	}

	public void CheckMusicIsOn(Toggle Status)
	{
	}

	public void ShowCharacterIntroatStartisON(Toggle Status)
	{
	}

	public void IsShowHint(Toggle Status)
	{
	}

	public void CheckSoundIsOn(Toggle Status)
	{
	}

	public void OnMOreApps()
	{
	}

	public void CheckMagneticEffectIsOn(Toggle Status)
	{
	}

	public void IsReportGenerate(Toggle Status)
	{
	}

	public void OnNumberOfJigsawPiecesButtonPressed()
	{
	}

	public void OnVisibleButtonPressed()
	{
	}

	public void OnStudentBtnPressed()
	{
	}

	public void OnViewReportCardPress()
	{
	}

	public void OnCloseButtonPressed()
	{
	}

	public void OnWhyItsFreeButtonPressed()
	{
	}

	private void enableRateClick()
	{
	}

	public void OnShareBtn(string ShareAppName)
	{
	}

	private void onNativeButtonPress()
	{
	}

	public void OnClickBtnAnimation(Transform Thisbtn)
	{
	}

	public void OnClickBtnAnimationNativeShare(Transform Thisbtn)
	{
	}

	private void callFollowFunction()
	{
	}

	private void OnScreenStatusUpdatedEvent(bool IsTrue, string screenName)
	{
	}

	private void followUsShow()
	{
	}

	private void openURL()
	{
	}

	private void onShowFollowUsInstaHandAnim()
	{
	}

	private void hideFllowHand()
	{
	}

	public void spawnHideMainScreenButtonPopUp()
	{
	}

	public void spawnGrownUPScreenModifyPopUp()
	{
	}

	private void FatherMotherPosUpdate()
	{
	}

	private void Reset()
	{
	}
}
