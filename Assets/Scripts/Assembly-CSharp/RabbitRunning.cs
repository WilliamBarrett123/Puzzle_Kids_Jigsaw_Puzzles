using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Spine;
using Spine.Unity;
using UnityEngine;

public class RabbitRunning : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CRabbitMoveAfterGoodJOb_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public RabbitRunning _003C_003E4__this;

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
		public _003CRabbitMoveAfterGoodJOb_003Ed__19(int _003C_003E1__state)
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
	private sealed class _003CRabbitPassWithJump_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public RabbitRunning _003C_003E4__this;

		private int _003Ci_003E5__2;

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
		public _003CRabbitPassWithJump_003Ed__16(int _003C_003E1__state)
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
	private sealed class _003CRabbitWithSketing_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public RabbitRunning _003C_003E4__this;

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
		public _003CRabbitWithSketing_003Ed__21(int _003C_003E1__state)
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

	public static RabbitRunning instance;

	private SkeletonAnimation RabbitSkelaton;

	private int rabbitdance;

	private int Sketboard_KickCount;

	public string AnimationState;

	[Header("Sound - RabbitRunning :")]
	public AudioClip GiftConfitteSound;

	public AudioClip GiftHappySound;

	public AudioClip StickerLaughSound;

	public AudioClip DoubleJumpSound;

	private bool IsAlreadyThrow;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void LionSkeletonAnimation_state_Event(TrackEntry TrackEntry, Event e)
	{
	}

	private void LionAnimationsCompleteCallbacks(TrackEntry TrackEntry)
	{
	}

	private void LionPassing()
	{
	}

	private void disableRuby()
	{
	}

	[IteratorStateMachine(typeof(_003CRabbitPassWithJump_003Ed__16))]
	public IEnumerator RabbitPassWithJump()
	{
		return null;
	}

	public void HideRabbit()
	{
	}

	public void GoodJobDance()
	{
	}

	[IteratorStateMachine(typeof(_003CRabbitMoveAfterGoodJOb_003Ed__19))]
	public IEnumerator RabbitMoveAfterGoodJOb()
	{
		return null;
	}

	public void StickerCollectScreenRabit()
	{
	}

	[IteratorStateMachine(typeof(_003CRabbitWithSketing_003Ed__21))]
	public IEnumerator RabbitWithSketing()
	{
		return null;
	}

	private void ResolutionDetector_OnResolutionChangedEventForGoodJob(Vector2 obj)
	{
	}

	private void ResolutionDetector_OnResolutionChangedEventForStickerCollect(Vector2 obj)
	{
	}

	private void OnDisable()
	{
	}
}
