using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class RealPuzzleAudioBundleManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public List<string> lstDownloadBundle;

		public int i;

		public Func<RealPuzzleDownloadAssetBundleDetails, bool> _003C_003E9__1;

		internal bool _003CFillRealImageDownloadSpriteList_003Eb__1(RealPuzzleDownloadAssetBundleDetails f)
		{
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003CDownloadNewAssetFromServer_Patch_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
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
		public _003CDownloadNewAssetFromServer_Patch_003Ed__17(int _003C_003E1__state)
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
	private sealed class _003CFillRealImageDownloadSpriteList_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public bool isFromStart;

		public RealPuzzleAudioBundleManager _003C_003E4__this;

		private _003C_003Ec__DisplayClass14_0 _003C_003E8__1;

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
		public _003CFillRealImageDownloadSpriteList_003Ed__14(int _003C_003E1__state)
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
	private sealed class _003CgetObjectSoundFromDownloadAsset_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string assetName;

		public string Clipname;

		public Action<AudioClip> callBack;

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
		public _003CgetObjectSoundFromDownloadAsset_003Ed__20(int _003C_003E1__state)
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
	private sealed class _003CgetObjectVoiceFromDownloadAsset_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string assetName;

		public string Clipname;

		public Action<AudioClip> callBack;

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
		public _003CgetObjectVoiceFromDownloadAsset_003Ed__21(int _003C_003E1__state)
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

	public static RealPuzzleAudioBundleManager Instance;

	public List<RealPuzzleDetails> lstRealImageSpriteName;

	public List<RealPuzzleDownloadAssetBundleDetails> lstRealPuzzleBundleDetails;

	[SerializeField]
	private List<CategoriesIcons> lstCategoriesIcons;

	private int defaultImagesCounts;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void Start()
	{
	}

	private void OnDisable()
	{
	}

	public Sprite BundleIconByCategoryName(string catName, bool isForDownloaded)
	{
		return null;
	}

	public bool isAWSPackDependentAllBundleDownloaded(string packName)
	{
		return false;
	}

	public bool isCategoryDependentAnyBundleDownloaded(string packName)
	{
		return false;
	}

	public List<string> GetAWSPackDependentBundleNamesList(string packName)
	{
		return null;
	}

	public string GetCategoryToOpenName(string bundleName)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CFillRealImageDownloadSpriteList_003Ed__14))]
	private IEnumerator FillRealImageDownloadSpriteList(bool isFromStart)
	{
		return null;
	}

	private string GetNewCategorisedBundleNameFromCategory(string categoryName)
	{
		return null;
	}

	public void ApplyCategorySorting()
	{
	}

	[IteratorStateMachine(typeof(_003CDownloadNewAssetFromServer_Patch_003Ed__17))]
	private IEnumerator DownloadNewAssetFromServer_Patch()
	{
		return null;
	}

	public void ApplyODRFlowAfterBundlesDownloaded()
	{
	}

	public Sprite getSpriteFromDownloadAsset(string assetName, string assetSpriteName)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CgetObjectSoundFromDownloadAsset_003Ed__20))]
	public IEnumerator getObjectSoundFromDownloadAsset(string assetName, string Clipname, Action<AudioClip> callBack)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CgetObjectVoiceFromDownloadAsset_003Ed__21))]
	public IEnumerator getObjectVoiceFromDownloadAsset(string assetName, string Clipname, Action<AudioClip> callBack)
	{
		return null;
	}

	public Sprite getSpriteFromDownloadAsset(string assetSpriteName)
	{
		return null;
	}

	public string GetNewAssetPackName(string oldName)
	{
		return null;
	}

	private void OnDownloadedAssetBundle(AssetInfo _AssetInfo)
	{
	}

	private void RemoveDependentOldBundles(string assetName)
	{
	}
}
