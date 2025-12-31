using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class InputControllerCC : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CEnableInputAfterDelay_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delay;

		private float _003CpauseTime_003E5__2;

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
		public _003CEnableInputAfterDelay_003Ed__14(int _003C_003E1__state)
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

	public static InputControllerCC Instance;

	private static bool _canInput;

	public const float universanDelay = 0.4f;

	public const float universanGamePlayCloseDelay = 0.5f;

	public static bool canInput => false;

	public static event Action<bool> OnBackButtonPressedEvent
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void Awake()
	{
	}

	public void DisableInput()
	{
	}

	public void EnableInput()
	{
	}

	public void DisableInputForDelay(float delay = 0.5f)
	{
	}

	public void DisableInputForDelayKeyBoard(float delay = 0.5f)
	{
	}

	[IteratorStateMachine(typeof(_003CEnableInputAfterDelay_003Ed__14))]
	private IEnumerator EnableInputAfterDelay(float delay)
	{
		return null;
	}

	private void Update()
	{
	}

	private bool isBackButtonClick()
	{
		return false;
	}
}
