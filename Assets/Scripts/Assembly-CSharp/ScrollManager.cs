using UnityEngine;
using UnityEngine.EventSystems;

public class ScrollManager : MonoBehaviour, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IScrollHandler, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
	public Transform top;

	public Transform Bottom;

	private Vector3 posTop;

	private Vector3 posBottom;

	public void OnPointerDown(PointerEventData eventData)
	{
	}

	public void OnPointerUp(PointerEventData eventData)
	{
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
	}

	public void OnDrag(PointerEventData eventData)
	{
	}

	public void OnEndDrag(PointerEventData eventData)
	{
	}

	public void OnScroll(PointerEventData eventData)
	{
	}

	private void Update()
	{
	}

	public void OnPointerExit(PointerEventData eventData)
	{
	}
}
