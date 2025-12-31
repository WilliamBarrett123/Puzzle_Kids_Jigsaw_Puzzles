using UnityEngine;
using UnityEngine.UI;

public class starforgame : MonoBehaviour
{
	[SerializeField]
	private GameObject MainContainer;

	[SerializeField]
	private GameObject ThankFor4Container;

	[SerializeField]
	private GameObject starContainer;

	[SerializeField]
	private GameObject ThankFor5Container;

	[SerializeField]
	private Text txt_5starLoveGame;

	[SerializeField]
	private AudioClip audio_ThumsUp;

	private int starCount;

	private bool isClosePressed;

	private int count;

	private float SpawnTime;

	[HideInInspector]
	public string Currentfeedback;

	[SerializeField]
	private InputField InputField;

	private Transform Confetti;

	private void Start()
	{
	}

	private void SelectFirstSelectableAfterDelay()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void EnableAnimator()
	{
	}

	private void DisableAnimator()
	{
	}

	private void Update()
	{
	}

	private void eventGet(int starNum)
	{
	}

	private void changeContainer()
	{
	}

	private void DestroyConfetti()
	{
	}

	private void SpawnConfetti()
	{
	}

	private void PlayThankYouSound()
	{
	}

	private void OnCloseButton()
	{
	}

	private void CallAfterClose()
	{
	}

	public void Close_Button_Pressed()
	{
	}
}
