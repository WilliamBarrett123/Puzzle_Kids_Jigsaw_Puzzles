using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class PuzzleGameplay : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass73_0
	{
		public AudioClip objectsound;

		internal void _003COnPuzzleComplete_003Eb__0(AudioClip returnClip)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass73_1
	{
		public AudioClip objectsound;

		internal void _003COnPuzzleComplete_003Eb__1(AudioClip returnClip)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass73_2
	{
		public AudioClip VoiceSound;

		internal void _003COnPuzzleComplete_003Eb__2(AudioClip returnClip)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass73_3
	{
		public AudioClip VoiceSound;

		internal void _003COnPuzzleComplete_003Eb__3(AudioClip returnClip)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass90_0
	{
		public Transform displayTextTransform;

		public Vector3 pointZero;

		public TweenCallback _003C_003E9__0;

		internal void _003CDisplayChangeLanguageCount_003Eb__0()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CCallingAnimationForBlackboxIenum_003Ed__59 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PuzzleGameplay _003C_003E4__this;

		private IEnumerator _003C_003E7__wrap1;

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
		public _003CCallingAnimationForBlackboxIenum_003Ed__59(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CClose_003Ed__77 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PuzzleGameplay _003C_003E4__this;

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
		public _003CClose_003Ed__77(int _003C_003E1__state)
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
	private sealed class _003CDisplayChangeLanguageCount_003Ed__90 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PuzzleGameplay _003C_003E4__this;

		private _003C_003Ec__DisplayClass90_0 _003C_003E8__1;

		private Text _003CdisplayNumber_003E5__2;

		private Vector3 _003CpointOne_003E5__3;

		private int _003Ci_003E5__4;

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
		public _003CDisplayChangeLanguageCount_003Ed__90(int _003C_003E1__state)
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
	private sealed class _003CHandCoroutin_003Ed__62 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PuzzleGameplay _003C_003E4__this;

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
		public _003CHandCoroutin_003Ed__62(int _003C_003E1__state)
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
	private sealed class _003CLoadPiece_003Ed__53 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PuzzleGameplay _003C_003E4__this;

		public float time;

		public bool isPiecesUpdated;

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
		public _003CLoadPiece_003Ed__53(int _003C_003E1__state)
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
	private sealed class _003COnNextFun_003Ed__79 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PuzzleGameplay _003C_003E4__this;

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
		public _003COnNextFun_003Ed__79(int _003C_003E1__state)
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
	private sealed class _003COnPuzzleComplete_003Ed__73 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PuzzleGameplay _003C_003E4__this;

		private _003C_003Ec__DisplayClass73_0 _003C_003E8__1;

		private _003C_003Ec__DisplayClass73_1 _003C_003E8__2;

		private _003C_003Ec__DisplayClass73_2 _003C_003E8__3;

		private _003C_003Ec__DisplayClass73_3 _003C_003E8__4;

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
		public _003COnPuzzleComplete_003Ed__73(int _003C_003E1__state)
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
	private sealed class _003CSetIntroState_003Ed__55 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PuzzleGameplay _003C_003E4__this;

		private int _003CsoundCounter_003E5__2;

		private IEnumerator _003C_003E7__wrap2;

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
		public _003CSetIntroState_003Ed__55(int _003C_003E1__state)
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

	public static PuzzleGameplay Instance;

	public string ImageName;

	public string MainElementNameForXML;

	public string ImageBundleName;

	public string ImageBundlePackName;

	private RealPuzzleDetails currentImage;

	[SerializeField]
	private Transform MainPanel;

	[SerializeField]
	private Transform AnsPanelParent;

	[SerializeField]
	private Transform AnsPanel;

	[SerializeField]
	private Transform TimerParent;

	public Transform btnChangePieces;

	public Transform BoardImage;

	private string PuzzleType;

	private GameObject JigsawPuzzleParent;

	private GameObject MainGrid;

	private GameObject SelectedPuzzlePiece;

	private GameObject Lion;

	private List<GameObject> ListOfPuzzleBlock;

	private int totalCount;

	private int Row;

	private int Column;

	private int SetPieceCount;

	private int TotalPieceCount;

	private bool IsMOtivatedScreen;

	private List<string> ListSolvedPuzzledPiece;

	private string[] SolvedPuzzledArray;

	private string[] puzzleArray;

	public Sprite MainImageRef;

	private Transform Conffitee;

	private GameObject ButterFly;

	private GameObject JigsawPuzzleBack;

	private GameObject BlockParent;

	private GameObject Hint;

	private float MagneticDistance;

	public GameObject TimeObject;

	public GameObject HintTargetObject;

	public GameObject HintStartObject;

	public GameObject HintObject;

	private string displayTime;

	[Header("Sound - Drag&MatchMode :")]
	public AudioClip ObjIntroSound;

	public AudioClip ObjectPickSound;

	public AudioClip RightMatchSound;

	public AudioClip WrongMatchSound;

	public AudioClip MagicHat;

	public AudioClip BoardParticleSound;

	public AudioClip ImageChangeEffect;

	private int callMagicAnimation;

	private List<RealPuzzleDetails> lstlocalSpriteName;

	private string helpPrefName;

	private Vector3 ansMaskBorderScale;

	private float maskBorderOffset;

	private int TotalSeconds;

	private int TimerSecond;

	private bool isAppHasFocus;

	[SerializeField]
	private GameObject BlackBackground_Loading;

	[SerializeField]
	private GameObject Loading1;

	[SerializeField]
	private GameObject Loading2;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	public bool OnBackPressed()
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CLoadPiece_003Ed__53))]
	private IEnumerator LoadPiece(float time, bool isPiecesUpdated = false)
	{
		return null;
	}

	private void CheckForJigsawSettingScreen()
	{
	}

	[IteratorStateMachine(typeof(_003CSetIntroState_003Ed__55))]
	private IEnumerator SetIntroState()
	{
		return null;
	}

	public string GetProgressData(string attrName)
	{
		return null;
	}

	private void SetProgressData(string attrName, string val)
	{
	}

	private void AnimationForBlackboxPiece()
	{
	}

	[IteratorStateMachine(typeof(_003CCallingAnimationForBlackboxIenum_003Ed__59))]
	private IEnumerator CallingAnimationForBlackboxIenum()
	{
		return null;
	}

	public void HandHelp()
	{
	}

	[IteratorStateMachine(typeof(_003CHandCoroutin_003Ed__62))]
	private IEnumerator HandCoroutin()
	{
		return null;
	}

	public void StopHelp()
	{
	}

	public void SetParentingOfNewObjectFirstTime(int i)
	{
	}

	public void SetTimerProgress()
	{
	}

	private void PlayMotivationalSound()
	{
	}

	private void OnDisable()
	{
	}

	private void OnEnable()
	{
	}

	private void OnObjectTouchStartEndEvent(GameObject objDrag, bool isStart, bool isPlaceOnWrong, GameObject objDropOn)
	{
	}

	private void OnResultSuccessfully(GameObject objDrag, GameObject objDropOn)
	{
	}

	[IteratorStateMachine(typeof(_003COnPuzzleComplete_003Ed__73))]
	private IEnumerator OnPuzzleComplete()
	{
		return null;
	}

	public void SaveDataToXml(double Totalseconds, int completionPer)
	{
	}

	public void PuzzlePiceseSelection()
	{
	}

	public void BoardParticlesParticle()
	{
	}

	[IteratorStateMachine(typeof(_003CClose_003Ed__77))]
	public IEnumerator Close()
	{
		return null;
	}

	public void OnNext()
	{
	}

	[IteratorStateMachine(typeof(_003COnNextFun_003Ed__79))]
	private IEnumerator OnNextFun()
	{
		return null;
	}

	public void OnApplicationFocus(bool hasFocus)
	{
	}

	private void OnApplicationPause(bool hasFocus)
	{
	}

	public void RabbitCondition(string PuzzleType, int count)
	{
	}

	public void OnChangePiecesButtonClick(GameObject thisGameObject)
	{
	}

	public void OnChangePiecesButtonDown()
	{
	}

	public void OnChangePiecesButtonUp()
	{
	}

	[IteratorStateMachine(typeof(_003CDisplayChangeLanguageCount_003Ed__90))]
	private IEnumerator DisplayChangeLanguageCount()
	{
		return null;
	}

	private void InvokePuzzleOptionLoadingCancel()
	{
	}

	public void OnPuzzlePiceseSelectionOpen()
	{
	}
}
