using UnityEngine;

public class LionPosition : MonoBehaviour
{
	public Vector3 BelowExtraTallFold6ScreenPosition;

	public Vector3 ExtraTallFold6ScreenPosition;

	public Vector3 ExtraTallScreenPosition;

	public Vector3 TallScreenPosition;

	public Vector3 NormalTallScreenPosition;

	public Vector3 NormalScreenPosition;

	public Vector3 WideScreenPosition;

	public Vector3 ExtraWideScreenPosition;

	public bool isLionPosUpdate;

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void ResolutionDetector_OnResolutionChangedEvent(Vector2 obj)
	{
	}

	public void UpdateResolution()
	{
	}
}
