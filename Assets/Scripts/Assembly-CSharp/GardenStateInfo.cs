using DG.Tweening;
using UnityEngine;

public class GardenStateInfo : MonoBehaviour
{
	[HideInInspector]
	public Transform _Viewport;

	[HideInInspector]
	public Transform _Content;

	[HideInInspector]
	public int AnimCounter;

	[HideInInspector]
	public bool IsActivityFree;

	[HideInInspector]
	public Ease LineareaseType;

	public CharacterPrefix currentCharacterPrefix;

	public int characterActivityOffSet;

	private Transform _layer1;

	private Transform _layer2;

	private Transform _layer4;

	private Transform _bglayer;

	private void Start()
	{
	}

	public void SetAltrnateParent(bool IsContent = false, ICharacter character = null)
	{
	}

	public void ReSpawnObjects(Status status, GameObject spwanObject, float scale = 1f)
	{
	}

	public static string GetActivityWithPrefix(ICharacter character, string activityName)
	{
		return null;
	}

	public static string GetActivitySongWithPrefix(ICharacter character, string activityName)
	{
		return null;
	}

	protected void SetActivityLayer(GameObject thisActivityObject)
	{
	}
}
