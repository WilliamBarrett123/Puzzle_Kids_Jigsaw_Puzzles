using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SelectScrollObject : MonoBehaviour, ISelectHandler, IEventSystemHandler
{
	public ScrollRect itemScrollbar;

	public RectTransform ScrollContent;

	public float Row_ID;

	public float TotalNoOFRow;

	public bool isUseExtensionMethod;

	public bool isnavHelp;

	public void OnSelect(BaseEventData eventData)
	{
	}

	public void OnScrollToCurrentItem()
	{
	}
}
