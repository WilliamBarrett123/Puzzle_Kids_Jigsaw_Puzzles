using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CharacterPuzzleBundleManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CFillImageDownloadSpriteList_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public bool isFromStart;

		public CharacterPuzzleBundleManager _003C_003E4__this;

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
		public _003CFillImageDownloadSpriteList_003Ed__8(int _003C_003E1__state)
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

	public static CharacterPuzzleBundleManager Instance;

	public List<RealPuzzleDetails> lstCharImageSpriteName;

	public List<RealPuzzleDownloadAssetBundleDetails> lstCharacterPuzzleBundleDetails;

	private int defaultImagesCounts;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Start()
	{
	}

	[IteratorStateMachine(typeof(_003CFillImageDownloadSpriteList_003Ed__8))]
	private IEnumerator FillImageDownloadSpriteList(bool isFromStart)
	{
		return null;
	}

	public void ApplyCategorySorting()
	{
	}

	private void OnDownloadedAssetBundle(AssetInfo _AssetInfo)
	{
	}

	public Sprite getSpriteFromDownloadAsset(string bundleName, string imgId, string fileName)
	{
		return null;
	}

	public Sprite getThumbnailFromDownloadAsset(string bundleName, string imgId, string fileName)
	{
		return null;
	}

	public TextAsset getTextAssetFromDownloadAsset(string bundleName, string imgId, string fileName)
	{
		return null;
	}

	public AudioClip getObjectSoundFromDownloadAsset(string assetName, string Clipname)
	{
		return null;
	}

	public string GetNewAssetPackName(string oldName)
	{
		return null;
	}
}
