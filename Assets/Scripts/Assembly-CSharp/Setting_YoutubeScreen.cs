using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

public class Setting_YoutubeScreen : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CVideoButtonClick_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string VideoName;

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
		public _003CVideoButtonClick_003Ed__3(int _003C_003E1__state)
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

	public void OnPointerDownButton(BaseEventData PointerObj)
	{
	}

	public void OnVisitButtonClick(Transform clickedbutton)
	{
	}

	public void OnVideosButtonClick(string VideoName)
	{
	}

	[IteratorStateMachine(typeof(_003CVideoButtonClick_003Ed__3))]
	private IEnumerator VideoButtonClick(string VideoName)
	{
		return null;
	}

	private void OnCloseButtonClick()
	{
	}
}
