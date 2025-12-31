using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Spine;
using Spine.Unity;
using UnityEngine;

public class TrempolineJump : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public TrempolineJump _003C_003E4__this;

		public bool AnimDone;

		internal void _003CStartMoveAnimation_003Eb__0()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003COnTrempolineTouch_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TrempolineJump _003C_003E4__this;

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
		public _003COnTrempolineTouch_003Ed__16(int _003C_003E1__state)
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
	private sealed class _003CStartMoveAnimation_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TrempolineJump _003C_003E4__this;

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
		public _003CStartMoveAnimation_003Ed__14(int _003C_003E1__state)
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
	private Transform trempoline_1;

	[SerializeField]
	private Transform trempoline_2;

	[SerializeField]
	private Transform trempoline_3;

	[SerializeField]
	private Transform trempoline_4;

	[SerializeField]
	private SkeletonGraphic _trempolineJumpSpine;

	[SerializeField]
	private AudioSource _audio_src;

	[SerializeField]
	private AudioClip audio_clip_bg;

	[SerializeField]
	private List<AudioClip> _trempolineJump;

	[SerializeField]
	private List<AudioClip> _lucasJump;

	[SerializeField]
	private AnimationCurve curve;

	private int count;

	private float animationTime;

	public void InitLucasAndTrempolineAnim()
	{
	}

	public void StartAnimationForTrempoline()
	{
	}

	[IteratorStateMachine(typeof(_003CStartMoveAnimation_003Ed__14))]
	private IEnumerator StartMoveAnimation()
	{
		return null;
	}

	private void OnAnimComplete()
	{
	}

	[IteratorStateMachine(typeof(_003COnTrempolineTouch_003Ed__16))]
	private IEnumerator OnTrempolineTouch()
	{
		return null;
	}

	private void _lionSpineChar_Anim_Event_callbacks(TrackEntry trackEntry, Event e)
	{
	}

	private void OnDisable()
	{
	}

	public void ResetTrampolineAnimation()
	{
	}
}
