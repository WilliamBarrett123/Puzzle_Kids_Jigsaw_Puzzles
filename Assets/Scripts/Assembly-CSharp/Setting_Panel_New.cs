using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Setting_Panel_New : MonoBehaviour
{
	public enum ScreenList
	{
		Home = 0,
		Settings = 1,
		ParentApps = 2,
		Worksheets = 3
	}

	[Serializable]
	private class scrrenWisePanel
	{
		public string ScreenName;

		public List<GameObject> lstCurrentPanel;
	}

	[CompilerGenerated]
	private sealed class _003CCheckReviewConditions_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Setting_Panel_New _003C_003E4__this;

		private int _003CSettingLaunchCount_003E5__2;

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
		public _003CCheckReviewConditions_003Ed__15(int _003C_003E1__state)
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
	private sealed class _003CShowNativeReviewAfterDelay_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delay;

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
		public _003CShowNativeReviewAfterDelay_003Ed__17(int _003C_003E1__state)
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
	private sealed class _003CshowRateUsAutoLaunch_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delay;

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
		public _003CshowRateUsAutoLaunch_003Ed__16(int _003C_003E1__state)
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

	public static Setting_Panel_New Instance;

	public ScreenList currentActiveScreen;

	[SerializeField]
	private List<scrrenWisePanel> lstScreenViseObject;

	[SerializeField]
	private Transform ClickRingAnimation;

	[SerializeField]
	private Transform NotchBackground;

	[SerializeField]
	private Transform iPadBackground;

	[SerializeField]
	private Transform MainSelectionPanel;

	[SerializeField]
	private AudioClip topPanelClick;

	private Camera mainCamera;

	[SerializeField]
	private GameObject Ad_icon;

	private Vector3 currPos;

	private Transform ParticleObj;

	private bool AllowInput;

	private bool isDefaultOpen;

	[SerializeField]
	private GameObject HomeContent;

	[SerializeField]
	private GameObject SettingContent;

	[SerializeField]
	private GameObject ParentContent;

	[SerializeField]
	private Transform ButtonHome;

	[SerializeField]
	private Transform ButtonSetting;

	[SerializeField]
	private Transform ButtonParent;

	private bool isRequestedForDownloadBanner;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private void EnableDisableParentApps()
	{
	}

	[IteratorStateMachine(typeof(_003CCheckReviewConditions_003Ed__15))]
	public IEnumerator CheckReviewConditions(bool isFromDownload = false)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CshowRateUsAutoLaunch_003Ed__16))]
	private IEnumerator showRateUsAutoLaunch(float delay)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CShowNativeReviewAfterDelay_003Ed__17))]
	public IEnumerator ShowNativeReviewAfterDelay(float delay = 0f)
	{
		return null;
	}

	private void onLanguageChange(Locale locale)
	{
	}

	private void OnDisable()
	{
	}

	private void ResolutionDetector_OnResolutionChangedEvent(Vector2 obj)
	{
	}

	public void BtnClickRingParticle()
	{
	}

	private Color ClickRingColorCode(ScreenList name)
	{
		return default(Color);
	}

	public void ScaleAnimation(Transform thisTransform, Action<bool> callback = null)
	{
	}

	public void DeviceBackCall()
	{
	}

	public void HeaderButtonClick(Transform transform)
	{
	}

	private void AdjustBottomPanelContent(Transform transform)
	{
	}

	private void AdjustTopPanel(Transform transform)
	{
	}

	public void onButtonClickSoundForSetting()
	{
	}

	public void onCloseButtonPressed(GameObject thisGameObject)
	{
	}

	private void Close()
	{
	}

	public void RequestForDownloadBannerBundle()
	{
	}

	private void OnDownloadedAssetBundle(AssetInfo _AssetInfo)
	{
	}
}
