using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CharacterPuzzleEpisode : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CFillKeyboardDataAfterDelay_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CharacterPuzzleEpisode _003C_003E4__this;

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
		public _003CFillKeyboardDataAfterDelay_003Ed__23(int _003C_003E1__state)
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
	private sealed class _003CLoadPuzzleModeGamePlay_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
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
		public _003CLoadPuzzleModeGamePlay_003Ed__21(int _003C_003E1__state)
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
	private sealed class _003COnDownloadedAssetBundleResult_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AssetInfo _AssetInfo;

		public CharacterPuzzleEpisode _003C_003E4__this;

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
		public _003COnDownloadedAssetBundleResult_003Ed__17(int _003C_003E1__state)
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
	private sealed class _003CStart_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CharacterPuzzleEpisode _003C_003E4__this;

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
		public _003CStart_003Ed__11(int _003C_003E1__state)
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

	[SerializeField]
	private AudioClip SelectPuzzlePopUpSound;

	[SerializeField]
	private Transform cloneItem;

	[SerializeField]
	private Transform characterbundle1;

	[SerializeField]
	private Transform characterbundle2;

	[SerializeField]
	private Transform characterbundle3;

	[SerializeField]
	private Transform scrollContent;

	[SerializeField]
	private Transform btnClose;

	[SerializeField]
	private GameObject badge_animation;

	public bool isfromGameplayBack;

	private string MainElementNameForXML;

	private int numOfColums;

	private void OnEnable()
	{
	}

	[IteratorStateMachine(typeof(_003CStart_003Ed__11))]
	private IEnumerator Start()
	{
		return null;
	}

	private void OnDisable()
	{
	}

	private void FillImagesData()
	{
	}

	private void SetProgressData(GameObject objItem, RealPuzzleDetails objData)
	{
	}

	public void onClickBundlePack(GameObject btnBundle)
	{
	}

	private void OnDownloadedAssetBundle(AssetInfo _AssetInfo)
	{
	}

	[IteratorStateMachine(typeof(_003COnDownloadedAssetBundleResult_003Ed__17))]
	private IEnumerator OnDownloadedAssetBundleResult(AssetInfo _AssetInfo)
	{
		return null;
	}

	private void AssetDownloadProgress(AssetInfo _AssetInfo)
	{
	}

	public void OnCloseButtonClick(GameObject thisGameObject)
	{
	}

	public void OnImageSelection(GameObject ImageName)
	{
	}

	[IteratorStateMachine(typeof(_003CLoadPuzzleModeGamePlay_003Ed__21))]
	private IEnumerator LoadPuzzleModeGamePlay()
	{
		return null;
	}

	private void ResolutionDetector_OnResolutionChangedEvent(Vector2 obj)
	{
	}

	[IteratorStateMachine(typeof(_003CFillKeyboardDataAfterDelay_003Ed__23))]
	private IEnumerator FillKeyboardDataAfterDelay()
	{
		return null;
	}

	public void AddSelectableInListForNavigation()
	{
	}

	private void AddIntoSelectableList(GameObject selectableGameobject, bool isAddIntoDefaultlist = false)
	{
	}

	private void ClearSelectableList()
	{
	}
}
