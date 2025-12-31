using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class CollectSticker : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CBottomBoardUp_003Ed__31 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CollectSticker _003C_003E4__this;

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
		public _003CBottomBoardUp_003Ed__31(int _003C_003E1__state)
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
	private sealed class _003CStart_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CollectSticker _003C_003E4__this;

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
		public _003CStart_003Ed__28(int _003C_003E1__state)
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
	private sealed class _003CStickerCompleteParticle_003Ed__39 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject target;

		public CollectSticker _003C_003E4__this;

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
		public _003CStickerCompleteParticle_003Ed__39(int _003C_003E1__state)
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

	public static CollectSticker Instance;

	private Transform lastChild;

	private Transform ParentObj;

	private Transform stickerTrail;

	private Transform PreviosStickerParticles;

	[SerializeField]
	private Button btnNext;

	[SerializeField]
	private Button btnPrevious;

	[SerializeField]
	private Transform cloneObjBottom;

	[SerializeField]
	private GameObject stickerParent;

	private GameObject target;

	private GameObject stickerHint;

	private bool isMouseDrag;

	private Vector3 offset;

	private bool TriggerEnter;

	private GameObject ButterFly;

	[Header("Sound - Sticker :")]
	public AudioClip StickerPickSound;

	public AudioClip DropRightSound;

	public AudioClip DropWrongSound;

	private float scrollContentSize;

	private int Counter;

	private bool isBoardUp;

	private int finger_ID;

	private float MinValue;

	private float nextMinVal;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnResultSuccessfully(GameObject objDrag, GameObject objDropOn)
	{
	}

	private void OnObjectTouchStartEndEvent(GameObject objDrag, bool isStart, bool isPlaceOnWrong, GameObject objDropOn)
	{
	}

	public void AddStickersIntoXml(string matchvalue, float x, float y, GameObject target)
	{
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
	}

	private void OnTriggerExit2D(Collider2D other)
	{
	}

	[IteratorStateMachine(typeof(_003CStart_003Ed__28))]
	private IEnumerator Start()
	{
		return null;
	}

	private void DisableLayoutAfterDelay()
	{
	}

	[IteratorStateMachine(typeof(_003CBottomBoardUp_003Ed__31))]
	private IEnumerator BottomBoardUp()
	{
		return null;
	}

	public void HandHelpControl()
	{
	}

	private GameObject ReturnClickedObjects(out RaycastHit2D hit, Touch _touch)
	{
		hit = default(RaycastHit2D);
		return null;
	}

	private GameObject ReturnClickedObject(out RaycastHit2D hit)
	{
		hit = default(RaycastHit2D);
		return null;
	}

	private void OnApplicationPause()
	{
	}

	private void OnApplicationFocus()
	{
	}

	private void FOCUS()
	{
	}

	[IteratorStateMachine(typeof(_003CStickerCompleteParticle_003Ed__39))]
	private IEnumerator StickerCompleteParticle(GameObject target)
	{
		return null;
	}

	public void OnNextButtonClick(Transform thisTransform)
	{
	}

	public void OnPreviousButtonClick(Transform thisTransform)
	{
	}

	private void setButtonVisibility()
	{
	}

	private void ResolutionDetector_OnResolutionChangedEvent(Vector2 Pos)
	{
	}
}
