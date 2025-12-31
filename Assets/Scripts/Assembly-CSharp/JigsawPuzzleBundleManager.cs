using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class JigsawPuzzleBundleManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDownloadNewAssetFromServer_Patch_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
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
		public _003CDownloadNewAssetFromServer_Patch_003Ed__19(int _003C_003E1__state)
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
	private sealed class _003CFillRealImageDownloadSpriteList_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public bool isFromStart;

		public JigsawPuzzleBundleManager _003C_003E4__this;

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
		public _003CFillRealImageDownloadSpriteList_003Ed__17(int _003C_003E1__state)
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

	public static JigsawPuzzleBundleManager Instance;

	public List<RealPuzzleDetails> lstRealImageSpriteName;

	public List<RealPuzzleDetails> lstSpriteNameShapePuzzle;

	public List<RealPuzzleDetails> lstSlidePuzzleImages;

	public List<RealPuzzleDownloadAssetBundleDetails> lstJigsawPuzzleBundleDetails;

	[SerializeField]
	private List<CategoriesIcons> lstCategoriesIcons;

	private int defaultImagesSlidePuzzleCounts;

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

	public string GetAWSPackNamesFromBundleName(string bundleName)
	{
		return null;
	}

	public string GetCategoryToOpenName(string bundleName)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CFillRealImageDownloadSpriteList_003Ed__17))]
	private IEnumerator FillRealImageDownloadSpriteList(bool isFromStart)
	{
		return null;
	}

	public void ApplyCategorySorting()
	{
	}

	[IteratorStateMachine(typeof(_003CDownloadNewAssetFromServer_Patch_003Ed__19))]
	private IEnumerator DownloadNewAssetFromServer_Patch()
	{
		return null;
	}

	public void ApplyODRFlowAfterBundlesDownloaded()
	{
	}

	private void OnDownloadedAssetBundle(AssetInfo _AssetInfo)
	{
	}

	public Sprite getSpriteFromDownloadAsset(string assetName, string assetSpriteName)
	{
		return null;
	}

	public string GetNewAssetPackName(string oldName)
	{
		return null;
	}
}
