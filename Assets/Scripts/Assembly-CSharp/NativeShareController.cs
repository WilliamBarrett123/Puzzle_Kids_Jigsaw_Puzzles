using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class NativeShareController : Singleton<NativeShareController>
{
	public enum nativeSharePlace
	{
		settingScreen = 0,
		quickFacts = 1,
		ourMission = 2,
		whyItsFree = 3,
		addEditUser = 4,
		kidsEducation = 5,
		ourStoryShare = 6
	}

	[CompilerGenerated]
	private sealed class _003CShareWithImage_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public NativeShareController _003C_003E4__this;

		private string _003CTitle_003E5__2;

		private string _003CSubject_003E5__3;

		private string _003CMessage_003E5__4;

		private string _003CfilePath_003E5__5;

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
		public _003CShareWithImage_003Ed__18(int _003C_003E1__state)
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

	private bool IsAppInstalled;

	private string selectedSharingOption;

	private string FBShareText;

	private string WhatsappShareText;

	private string TwitterShareText;

	private string GmailShareText_1;

	private string GmailShareText_2;

	private string GmailShareText_3;

	private string GeneralShareText;

	private string buildIdentifier;

	[HideInInspector]
	public string nativeShareButtonName;

	[SerializeField]
	private Texture2D our_StoreImageText;

	private void Start()
	{
	}

	private bool CheckForAppInstalled(string bundleID)
	{
		return false;
	}

	public void onNativeShare(string ApplicationName, nativeSharePlace screenName)
	{
	}

	private void onAndroidShare(string ApplicationName)
	{
	}

	public void onNativeShareWithImage()
	{
	}

	[IteratorStateMachine(typeof(_003CShareWithImage_003Ed__18))]
	private IEnumerator ShareWithImage()
	{
		return null;
	}

	private void setSharingString(nativeSharePlace shareFromScreen)
	{
	}
}
