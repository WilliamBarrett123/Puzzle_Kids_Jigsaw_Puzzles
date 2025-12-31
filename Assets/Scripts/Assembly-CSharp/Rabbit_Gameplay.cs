using Spine;
using Spine.Unity;
using UnityEngine;

public class Rabbit_Gameplay : MonoBehaviour
{
	public static Rabbit_Gameplay instance;

	private SkeletonGraphic LionSkeletonAnimation;

	public bool IsRabbitInScreen;

	public bool isRabbitGoodJob;

	public static int GoodJobCount;

	private int IdleCount;

	[Header("Sound - RabbitGamePlay :")]
	public AudioClip DoubleJumpSound;

	public AudioClip laughSound;

	public AudioClip matchJumpSound;

	public AudioSource thisAudioSource;

	public bool rubyGoingtoCC;

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private void resolutionEvent(Vector2 _temp)
	{
	}

	private void OnDisable()
	{
	}

	private void Awake()
	{
	}

	public void RabbitEntry()
	{
	}

	public void OnRightMatch()
	{
	}

	public void RabbitEnterWithBoard()
	{
	}

	public void HappyJumpRabbit()
	{
	}

	private void LionAnimationsCompleteCallbacks(TrackEntry TrackEntry)
	{
	}
}
