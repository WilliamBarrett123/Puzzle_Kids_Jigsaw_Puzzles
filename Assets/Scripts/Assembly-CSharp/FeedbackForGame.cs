using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class FeedbackForGame : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CPostUserFeedback_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string language;

		public string feedback;

		private UnityWebRequest _003Cwww_003E5__2;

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
		public _003CPostUserFeedback_003Ed__16(int _003C_003E1__state)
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

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[SerializeField]
	private GameObject MainContainer;

	[SerializeField]
	private GameObject ThankFor4Container;

	[SerializeField]
	private GameObject ThankFor5Container;

	[SerializeField]
	private Text txt_5starLoveGame;

	[SerializeField]
	private AudioClip audio_ThumsUp;

	[HideInInspector]
	public string Currentfeedback;

	[SerializeField]
	private InputField InputField;

	public void OnRateUsClick()
	{
	}

	public void OnFeedBackClick()
	{
	}

	private void Start()
	{
	}

	public void Close_Button_Pressed()
	{
	}

	public void OnStartInputField(GameObject btnAddObj)
	{
	}

	public void OnEnterFieldEnd()
	{
	}

	public void OnSendBtnClick(Transform thisTransform)
	{
	}

	private void PlayThankYouSound()
	{
	}

	private void SendFeedback()
	{
	}

	[IteratorStateMachine(typeof(_003CPostUserFeedback_003Ed__16))]
	private IEnumerator PostUserFeedback(string feedback, string language)
	{
		return null;
	}
}
