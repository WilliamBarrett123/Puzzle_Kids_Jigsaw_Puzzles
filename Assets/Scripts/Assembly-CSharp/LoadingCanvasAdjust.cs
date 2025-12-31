using UnityEngine;
using UnityEngine.UI;

public class LoadingCanvasAdjust : MonoBehaviour
{
	public static LoadingCanvasAdjust Instance;

	[SerializeField]
	private CanvasScaler _cs;

	[SerializeField]
	private GameObject Lucas;

	[SerializeField]
	private GameObject Ruby;

	[SerializeField]
	private GameObject LogoImage;

	[HideInInspector]
	public float scaleValue;

	[HideInInspector]
	public float desiredscale;

	[HideInInspector]
	public float AspectRatio;

	[HideInInspector]
	public bool allowScale;

	[HideInInspector]
	public bool allowLogoScale;

	public float targetAspectRatioHeight;

	public float targetAspectRatioWidth;

	[SerializeField]
	private GameObject LetterBoxGameObject;

	[SerializeField]
	private GameObject splashImage;

	[SerializeField]
	private Camera mainCamera;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void AspectHandler()
	{
	}

	private void OnApplicationPause(bool pause)
	{
	}

	private void OnApplicationFocus(bool pause)
	{
	}

	private void UpdateLetterboxing()
	{
	}
}
