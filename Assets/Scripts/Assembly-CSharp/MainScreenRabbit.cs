using Spine;
using Spine.Unity;
using UnityEngine;

public class MainScreenRabbit : MonoBehaviour
{
	public static MainScreenRabbit instance;

	[SerializeField]
	private SkeletonAnimation RabbitSkeletonAnimation;

	[SerializeField]
	private AudioClip RabbitIntro;

	[SerializeField]
	private AudioClip RabbitLaugh;

	private bool IsRabbitInScree;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnDisable()
	{
	}

	private void RabbitAnimationsEventCallbacks(TrackEntry TrackEntry, Event e)
	{
	}

	private void RabbitAnimationsCompleteCallbacks(TrackEntry TrackEntry)
	{
	}

	public void startCharacterAnimation(string charName, string AnimationPlaceName)
	{
	}

	public void RabbitBehindTree()
	{
	}

	public void RebbitBehindHome()
	{
	}
}
