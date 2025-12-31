using UnityEngine;
using UnityEngine.UI;

public static class UIExtensions
{
	private static Vector3[] corners;

	public static Bounds TransformBoundsTo(this RectTransform source, Transform target)
	{
		return default(Bounds);
	}

	public static float NormalizeScrollDistance(this ScrollRect scrollRect, int axis, float distance)
	{
		return 0f;
	}

	public static void ScrollToCeneter(this ScrollRect scrollRect, RectTransform target)
	{
	}

	public static void ScrollToCeneterHorizontal(this ScrollRect scrollRect, RectTransform target)
	{
	}

	public static float GetScrollToCeneterHorizontalValue(this ScrollRect scrollRect, RectTransform target)
	{
		return 0f;
	}

	public static float ScrollToRectCalc(this ScrollRect scrollRect, RectTransform target, RectTransform content)
	{
		return 0f;
	}

	public static void ScrollToRect(ScrollRect scrollRect, RectTransform target, RectTransform content)
	{
	}
}
