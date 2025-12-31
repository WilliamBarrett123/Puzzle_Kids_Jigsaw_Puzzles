using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ResolutionDetector : MonoBehaviour
{
	public static ResolutionDetector Instance;

	private Vector2 currentResolution;

	private Vector2 detectedResoltion;

	[HideInInspector]
	public float AspectRatio;

	[HideInInspector]
	public ScreenType screenType;

	[HideInInspector]
	public bool GamePauseEnable;

	private GameObject GamePause;

	private Transform ResCanvas;

	public RectTransform _NotchMain;

	public RectTransform _NotchCHild;

	[SerializeField]
	private GameObject LetterBoxGameObject;

	[SerializeField]
	private Camera mainCamera;

	private float minAspect;

	public float targetAspectRatioHeight;

	public float targetAspectRatioWidth;

	public static event Action<Vector2> OnResolutionChangedEvent
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void Start()
	{
	}

	private void CheckResolution()
	{
	}

	public void CheckResolutionManually()
	{
	}

	private void OnApplicationFocus(bool pause)
	{
	}

	private void OnApplicationPause(bool pause)
	{
	}

	private void CalculateAspectRation()
	{
	}

	public void CheckForPauseGame()
	{
	}

	public void ResumeGame()
	{
	}

	private void UpdateLetterboxing()
	{
	}

	public void GetNotchInfo()
	{
	}

	private void callEventForceFully()
	{
	}

	public bool isInMultiWindowMode()
	{
		return false;
	}

	public bool isInPictureInPictureMode()
	{
		return false;
	}
}
