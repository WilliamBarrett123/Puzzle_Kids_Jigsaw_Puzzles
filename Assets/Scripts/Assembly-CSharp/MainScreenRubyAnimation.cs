using System.Collections.Generic;
using Spine;
using Spine.Unity;
using UnityEngine;

public class MainScreenRubyAnimation : MonoBehaviour
{
	[SerializeField]
	private SkeletonAnimation RubyControl;

	private bool isFIRST;

	[SerializeField]
	private GameObject BallContainerLeft;

	[SerializeField]
	private GameObject BallContainerLeft1;

	[SerializeField]
	private GameObject BallContainerRight;

	[SerializeField]
	private GameObject BallContainerRight1;

	[SerializeField]
	private GameObject layer5Animator;

	[SerializeField]
	private GameObject layer6Aniamtor;

	[SerializeField]
	private GameObject Layer3Animator;

	private int MovingballoonsHashState;

	private List<AudioClip> AlreadyPlyedSounds;

	[SerializeField]
	private List<AudioClip> NewSoundPayingLst;

	[SerializeField]
	private AudioClip RubyHiSound;

	[SerializeField]
	private AudioClip RubyLaughSound;

	private int count;

	private int flow_counter;

	private int playing_counter;

	private void OnEnable()
	{
	}

	public void RubyEvent_Complete_CallBack_Theme(TrackEntry trackEntry)
	{
	}

	public void RubyEventCallBack(TrackEntry trackEntry, Event eventdata)
	{
	}

	private void SetRandomSounds(List<AudioClip> audioClips)
	{
	}

	public void RubyEvent_Complete_CallBack(TrackEntry trackEntry)
	{
	}
}
