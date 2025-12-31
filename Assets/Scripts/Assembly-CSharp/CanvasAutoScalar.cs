using UnityEngine;
using UnityEngine.UI;

public class CanvasAutoScalar : MonoBehaviour
{
	public static CanvasAutoScalar Instance;

	public float screenDefaultAspect;

	public static Vector2 lastReferenceResolution;

	public float screenAspect;

	public static float currentCanvasScalerHeight;

	public CanvasScaler _canvasScaler;

	private bool StartUpdate;

	private float aspectOnMinSize;

	private float SizehandlerAspect;

	public float canvasHeight;

	private float oldAspect;

	private void Awake()
	{
	}

	public void reCalculateData()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void UpdateCanvasScale()
	{
	}

	public Vector2 GetLastReference()
	{
		return default(Vector2);
	}

	public void ResetToDefaultPosition()
	{
	}
}
