using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class HideMainScreenButtons : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CSetToggleValue_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HideMainScreenButtons _003C_003E4__this;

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
		public _003CSetToggleValue_003Ed__15(int _003C_003E1__state)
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
	private GameObject IsMoreBtn;

	[SerializeField]
	private GameObject IsOurStorybtn;

	[SerializeField]
	private GameObject isLucasRoombtn;

	[SerializeField]
	private GameObject IsOurStoryContainer;

	[SerializeField]
	private GameObject DownloadIconLucasRoom;

	[SerializeField]
	private GameObject AlertIConLucasRoom;

	[SerializeField]
	private GameObject ProgressIconLucasRoom;

	[SerializeField]
	private GameObject _newShopAmazonIcon;

	[SerializeField]
	private GameObject _oldShopNonAmazonIcon;

	[SerializeField]
	private GameObject _shopIconIos;

	public static HideMainScreenButtons instance;

	private bool playAudio;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void Start()
	{
	}

	[IteratorStateMachine(typeof(_003CSetToggleValue_003Ed__15))]
	private IEnumerator SetToggleValue()
	{
		return null;
	}

	public void IsMoreApp(Toggle btn)
	{
	}

	public void IsOurStory(Toggle btn)
	{
	}

	public void onCloseClick(Transform thisGameObject)
	{
	}

	public void IsLucasRoomClick(Toggle btn)
	{
	}

	private void SetShopIcon()
	{
	}
}
