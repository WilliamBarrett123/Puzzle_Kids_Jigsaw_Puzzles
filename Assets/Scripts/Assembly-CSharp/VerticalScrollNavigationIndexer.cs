using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Selectable))]
public class VerticalScrollNavigationIndexer : MonoBehaviour, ISelectHandler, IEventSystemHandler
{
	public int verticalColumnID;

	private int totalVerticalColumn;

	public ScrollRect _scrollRect;

	public GameObject _scrollChildContent;

	private void Start()
	{
	}

	public void OnSelect(BaseEventData eventData)
	{
	}
}
