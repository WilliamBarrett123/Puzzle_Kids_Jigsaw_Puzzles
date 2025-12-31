using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class ModeEndBackground : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CScaleDownAtDestroy_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ModeEndBackground _003C_003E4__this;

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
		public _003CScaleDownAtDestroy_003Ed__13(int _003C_003E1__state)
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
	private Image backgroundMain;

	[SerializeField]
	private Image backgroundShadow;

	[SerializeField]
	private Image backgroundRays;

	[SerializeField]
	private AudioClip backgroundAudioClip;

	[Space]
	[Header("-- runtime update (editor use only) --")]
	public ConstantData.BackgroundColor ColorSelection;

	[SerializeField]
	private bool isRunTime;

	[SerializeField]
	private bool isResetToDefault;

	public float timeToPlay;

	public float waitTime;

	private void OnEnable()
	{
	}

	private void Update()
	{
	}

	private void SetColor()
	{
	}

	private void SetScaling()
	{
	}

	[IteratorStateMachine(typeof(_003CScaleDownAtDestroy_003Ed__13))]
	private IEnumerator ScaleDownAtDestroy()
	{
		return null;
	}

	private void OnDestroy()
	{
	}
}
