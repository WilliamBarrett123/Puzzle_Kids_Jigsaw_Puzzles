using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class LoadingScreenPuzzle : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CBarFill_003Ed__40 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LoadingScreenPuzzle _003C_003E4__this;

		private int _003CRandomDisplay_003E5__2;

		private int[] _003ClstDisplayNumber_003E5__3;

		private float _003CClipLength_003E5__4;

		private int _003Ci_003E5__5;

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
		public _003CBarFill_003Ed__40(int _003C_003E1__state)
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
	private sealed class _003CCallDealy_003Ed__41 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int startValue;

		public LoadingScreenPuzzle _003C_003E4__this;

		public int stopValue;

		private int _003Cj_003E5__2;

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
		public _003CCallDealy_003Ed__41(int _003C_003E1__state)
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
	private sealed class _003CStart_003Ed__38 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LoadingScreenPuzzle _003C_003E4__this;

		private int _003CrandomNumber_003E5__2;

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
		public _003CStart_003Ed__38(int _003C_003E1__state)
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
	private sealed class _003CStartVideoAnimations_003Ed__37 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LoadingScreenPuzzle _003C_003E4__this;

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
		public _003CStartVideoAnimations_003Ed__37(int _003C_003E1__state)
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
	private sealed class _003CStart_1_003Ed__39 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LoadingScreenPuzzle _003C_003E4__this;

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
		public _003CStart_1_003Ed__39(int _003C_003E1__state)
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

	public static LoadingScreenPuzzle Instance;

	[SerializeField]
	private Text txtPercentage;

	[SerializeField]
	private Text txtLoadingScreen;

	[SerializeField]
	private Image PercentageFill;

	private bool isStartCalled;

	private bool isCallCompletedVideo;

	private List<Locale> locales;

	public LocaleData localeData;

	[SerializeField]
	private AudioClip introClip;

	[SerializeField]
	private AudioSource introAudio;

	[SerializeField]
	private Transform yt_btn;

	[SerializeField]
	private Intro_Video_Friends objIntro_Video_Friends;

	public static bool isSplashImageActive;

	[SerializeField]
	private Transform Lucas;

	[SerializeField]
	private Transform Ruby;

	[SerializeField]
	private Transform LogoImage;

	[SerializeField]
	private Transform IntroContainer;

	public GameObject SplashImage;

	private float delay;

	private float duration;

	private float from_scale;

	private float to_scale;

	private float to_scale_ruby;

	private float to_scale_lucas;

	private float LucasStartPositionX;

	private float LucasStartPositionY;

	private float LandingPositionY;

	private float LandingPositionX;

	private float default_Aspect;

	private float CurrentAspect;

	private Vector2 rubyPosition;

	private Vector2 rubyPosition_dest;

	private Vector2 LucasPostition;

	private Vector2 lucasPostition_dest;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void StartIntroVideoPlacement()
	{
	}

	[IteratorStateMachine(typeof(_003CStartVideoAnimations_003Ed__37))]
	private IEnumerator StartVideoAnimations()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CStart_003Ed__38))]
	private IEnumerator Start()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CStart_1_003Ed__39))]
	private IEnumerator Start_1()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CBarFill_003Ed__40))]
	private IEnumerator BarFill()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CCallDealy_003Ed__41))]
	private IEnumerator CallDealy(int startValue, int stopValue)
	{
		return null;
	}

	public void OnAnimationCompletes()
	{
	}
}
