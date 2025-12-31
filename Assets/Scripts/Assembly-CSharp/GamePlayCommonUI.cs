using UnityEngine;

public class GamePlayCommonUI : Singleton<GamePlayCommonUI>
{
	[SerializeField]
	private GameObject GameplayBg;

	[SerializeField]
	private GameObject objBackground;

	public GameObject objClose;

	public Transform pickObjRectTrans;

	public void EnableDisableBackground(bool isEnable)
	{
	}

	public void EnableDisableClose(bool isEnable)
	{
	}

	public void MoveBackground()
	{
	}
}
