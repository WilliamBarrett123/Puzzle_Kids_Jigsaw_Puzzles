using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Google.Play.AssetDelivery;
using Google.Play.Common;
using UnityEngine;

public class GoogleAssetBundleManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public PlayAssetBundleRequest bundleRequest;

		public Func<bool> _003C_003E9__0;

		internal bool _003CLoadAssetBundleCoroutine_003Eb__0()
		{
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003CLoadAssetBundleCoroutine_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlayAssetBundleRequest bundleRequest;

		public string assetBundleName;

		private _003C_003Ec__DisplayClass2_0 _003C_003E8__1;

		public GoogleAssetBundleManager _003C_003E4__this;

		public Action<PlayAssetBundleRequest, bool> callback;

		private PlayAsyncOperation<ConfirmationDialogResult, AssetDeliveryErrorCode> _003CuserConfirmationOperation_003E5__2;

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
		public _003CLoadAssetBundleCoroutine_003Ed__2(int _003C_003E1__state)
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

	public static GoogleAssetBundleManager Instance;

	private void Awake()
	{
	}

	[IteratorStateMachine(typeof(_003CLoadAssetBundleCoroutine_003Ed__2))]
	public IEnumerator LoadAssetBundleCoroutine(PlayAssetBundleRequest bundleRequest, string assetBundleName, Action<PlayAssetBundleRequest, bool> callback)
	{
		return null;
	}

	public void GetErrorDataForAssetBundle(ref PlayAssetBundleRequest bundleRequest)
	{
	}

	public long CheckAssetBundleDownloadSize(string assetBundleName)
	{
		return 0L;
	}

	public void RemoveAssetBundle(string assetBundleName)
	{
	}
}
