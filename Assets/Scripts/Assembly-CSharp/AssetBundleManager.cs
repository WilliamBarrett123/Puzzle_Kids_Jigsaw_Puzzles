using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class AssetBundleManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CCheckForImagesBundleODRFlow_003Ed__26 : IEnumerator<object>, IEnumerator, IDisposable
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
		public _003CCheckForImagesBundleODRFlow_003Ed__26(int _003C_003E1__state)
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
	private sealed class _003CLoadLucasRoomRevampBundle_003Ed__36 : IEnumerator<object>, IEnumerator, IDisposable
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
		public _003CLoadLucasRoomRevampBundle_003Ed__36(int _003C_003E1__state)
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

	public static AssetBundleManager Instance;

	public static bool isErrorWhileDownloadDetectedLang;

	public static bool isLanguageDownloadSkiped;

	public static bool isEnableConnectionError;

	public static AssetBundle currentLangBundle;

	public static Dictionary<string, AssetInfo> dictDownloadedBundles;

	public static string engBundleName;

	[HideInInspector]
	public bool isDownloadingCanceledForcefully;

	[HideInInspector]
	public bool calledFromInternetError;

	[HideInInspector]
	public float downloadingProgress;

	public static bool isLanguagePatchBundleDownloading;

	public bool IsNoInternetPopupCalled;

	public GameObject loading;

	public static SoundsDetails objSoundsDetails;

	public bool isFirstLaunchDetection;

	public static string assetNameSpeech;

	public static string assetNameMoreAppsBanner;

	public static string assetNameLucasGardenBundle;

	public static string LucasRoomRevampBundle;

	public string FirstLaunchDownloadingBundle => null;

	private void Awake()
	{
	}

	private void ParseSoundsDetailsFile()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDownloadedAssetBundle(AssetInfo _AssetInfo)
	{
	}

	[IteratorStateMachine(typeof(_003CCheckForImagesBundleODRFlow_003Ed__26))]
	private IEnumerator CheckForImagesBundleODRFlow(float delay = 0f)
	{
		return null;
	}

	public static AudioClip LoadAudioFromAssetBundle(string _audioClip)
	{
		return null;
	}

	private void LoadSoundBundle()
	{
	}

	public void LoadEnglishBundle()
	{
	}

	private void LoadPatchSoundBundle()
	{
	}

	public bool isBundleContains(string assetName)
	{
		return false;
	}

	public AssetBundle GetAssetBundle(string assetName)
	{
		return null;
	}

	public void DownloadSpeechBundle()
	{
	}

	public void DownloadBannerBundle()
	{
	}

	public void LoadLucasGardenBundle()
	{
	}

	[IteratorStateMachine(typeof(_003CLoadLucasRoomRevampBundle_003Ed__36))]
	public IEnumerator LoadLucasRoomRevampBundle(float delay)
	{
		return null;
	}

	public bool IsSpeechBundleDownloaded()
	{
		return false;
	}

	public AudioClip GetAssetBundleSoundForSpeech(string SoundName)
	{
		return null;
	}

	public Sprite GetAssetBundleImageForBanner(string BannerName)
	{
		return null;
	}

	private void CallOnCloseEventOnNointernet()
	{
	}

	public void UnLoadAssetBundle(string assetBundleName)
	{
	}

	public string GetLocaleNameFromAssetBundle(string bundleName)
	{
		return null;
	}

	public void OnCloseCallEvent()
	{
	}

	public static AssetCategory GetCategoryFromAssetBundleName(string _bundleName)
	{
		return default(AssetCategory);
	}
}
