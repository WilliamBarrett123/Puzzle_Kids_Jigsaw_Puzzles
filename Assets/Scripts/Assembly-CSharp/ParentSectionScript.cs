using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class ParentSectionScript : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDelayOpenApplication_003Ed__36 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string URL;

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
		public _003CDelayOpenApplication_003Ed__36(int _003C_003E1__state)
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
	private sealed class _003COnStringMatch_003Ed__34 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ParentSectionScript _003C_003E4__this;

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
		public _003COnStringMatch_003Ed__34(int _003C_003E1__state)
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
	private sealed class _003CPlayClip_003Ed__51 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AudioClip CurrentClip;

		public ParentSectionScript _003C_003E4__this;

		public float Delay;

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
		public _003CPlayClip_003Ed__51(int _003C_003E1__state)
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
	private sealed class _003CWrongPassword_003Ed__45 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ParentSectionScript _003C_003E4__this;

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
		public _003CWrongPassword_003Ed__45(int _003C_003E1__state)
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
	private GameObject mom;

	[SerializeField]
	private GameObject dad;

	private Transform container;

	[HideInInspector]
	public string txtCurrentOpenScreen;

	private string txtDigit;

	private string cmprDigit;

	public Text RandomPassword;

	public Text RandomPassword_English;

	private Transform underLineContent;

	private string[] numberTxt;

	private GameObject backBtn;

	[SerializeField]
	private GameObject BgBlackMoreApps;

	[SerializeField]
	private GameObject Loading1;

	[SerializeField]
	private GameObject Loading2;

	[SerializeField]
	private Animator LanguageChangeHand;

	private string systemLanguage;

	[SerializeField]
	private Transform NumberPad_Panel;

	[SerializeField]
	private GameObject[] passwordText;

	[SerializeField]
	private GameObject[] TextPassword;

	[SerializeField]
	private GameObject PasswordContent;

	private int passwdCounter;

	private string combinedpassword;

	[SerializeField]
	private GameObject DefaulInput;

	[SerializeField]
	private GameObject NewInput;

	[SerializeField]
	private Text MiniText;

	[SerializeField]
	private GameObject inputArea;

	[SerializeField]
	private GameObject UserGuide_Text;

	[SerializeField]
	private GameObject UserGuide_Text1;

	[SerializeField]
	private GameObject UserGuide_Text2;

	private int GrownUpNumType;

	private void OnEnable()
	{
	}

	private void checkforInputDisplay()
	{
	}

	private void ResolutionDetector_OnResolutionChangedEvent(Vector2 obj)
	{
	}

	private void OnDisable()
	{
	}

	[IteratorStateMachine(typeof(_003COnStringMatch_003Ed__34))]
	private IEnumerator OnStringMatch()
	{
		return null;
	}

	public void OpenExternalURL(string URL, bool isBack = true)
	{
	}

	[IteratorStateMachine(typeof(_003CDelayOpenApplication_003Ed__36))]
	private IEnumerator DelayOpenApplication(string URL)
	{
		return null;
	}

	private void Start()
	{
	}

	private void MoveParents()
	{
	}

	private void Reset()
	{
	}

	private void EnableHandAnim()
	{
	}

	private void SetEqutionForNew()
	{
	}

	private void SetPasswordOld()
	{
	}

	private void OnUserInput_TextChanged(int a)
	{
	}

	public void OnNumberClick(string num)
	{
	}

	[IteratorStateMachine(typeof(_003CWrongPassword_003Ed__45))]
	private IEnumerator WrongPassword()
	{
		return null;
	}

	public void OnInputBack()
	{
	}

	public void OpenApplication()
	{
	}

	public void OnCloseButtonPressed()
	{
	}

	private void SetNumber()
	{
	}

	private void Update()
	{
	}

	[IteratorStateMachine(typeof(_003CPlayClip_003Ed__51))]
	private IEnumerator PlayClip(AudioClip CurrentClip, float Delay = 0f)
	{
		return null;
	}
}
