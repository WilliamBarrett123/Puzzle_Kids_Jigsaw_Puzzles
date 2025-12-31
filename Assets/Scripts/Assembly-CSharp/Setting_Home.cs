using UnityEngine;
using UnityEngine.UI;

public class Setting_Home : MonoBehaviour
{
	[SerializeField]
	private Sprite pagingEnable;

	[SerializeField]
	private Sprite pagingDisable;

	[SerializeField]
	private Image page_1;

	[SerializeField]
	private Image page_2;

	[SerializeField]
	private Image page_3;

	private int instCurrentPage;

	private float instNextAnimationTime;

	private string url;

	[SerializeField]
	private AudioSource thisAudioSource;

	[SerializeField]
	private GameObject soundPlayGameobject;

	[SerializeField]
	private GameObject instagramContent;

	[SerializeField]
	private GameObject instagramContentShop;

	[SerializeField]
	private GameObject goSpeechAudio;

	[SerializeField]
	private GameObject goSpeechText;

	[SerializeField]
	private GameObject btnRateUs;

	[SerializeField]
	private GameObject btnRateUs_2;

	[SerializeField]
	private GameObject btnOurstory;

	[SerializeField]
	private GameObject btnOurstory_2;

	[SerializeField]
	private GameObject btnPrintable_2;

	[SerializeField]
	private GameObject feedbackbtn;

	[SerializeField]
	private GameObject SocialPanel;

	[SerializeField]
	private GameObject SocialPanel_2;

	[SerializeField]
	private Selectable tabHomebutton;

	[SerializeField]
	private Selectable sound_0;

	private Slider ProgressBarParent;

	private Text txtRemainingTime;

	private Text txtCurrentTime;

	private int CurrentPlayClip;

	private float playedTime;

	private float remainingplayedTime;

	private Transform DownloadProgress;

	private Text txtDownloadProgress;

	[SerializeField]
	private Text txt_Msg;

	[SerializeField]
	private Text txt_Dave;

	[SerializeField]
	private Text txt_founderof;

	[SerializeField]
	private Text txt_parent;

	[SerializeField]
	private GameObject img_bottom;

	[SerializeField]
	private GameObject TopPanel;

	private bool isDownloadingBundle;

	private Transform currentPlayedTransform;

	public ScrollRect scroll;

	private float lastposition;

	private bool docheckonvaluechanged;

	private float delayforAnimation;

	private bool isArabicValSeted;

	private bool isDoScroll;

	private void OnEnable()
	{
	}

	private void OnVideoDownloadCompletedEvent(bool isresult)
	{
	}

	public void EnableDisablePlayIcon()
	{
	}

	private void OnLocaleChanged(Locale locale)
	{
	}

	private void SetlanguageText(bool videoDownloaded = false)
	{
	}

	private void OurStoryRateUsSocialPanel()
	{
	}

	private void OurStoryRateUsSocialPanelIOS(bool videoDownloaded = false)
	{
	}

	private void OnShare()
	{
	}

	public void onTranslationFeedbackButtonClicked(Transform thisTransform)
	{
	}

	private void OnDownloadSpeechAssetBundle(AssetBundle bundle)
	{
	}

	private void OnDownloadedAssetBundle(AssetInfo _AssetInfo)
	{
	}

	private void AssetDownloadProgress(AssetInfo _AssetInfo)
	{
	}

	private void OnDisable()
	{
	}

	public void onSpeechPlayButtonClicked(Transform thisTransform)
	{
	}

	public void onSpeechPauseButtonClicked(Transform thisTransform)
	{
	}

	public void onSpeechNormalPlayButtonClicked(Transform thisTransform)
	{
	}

	public void StopSoundifPlaying()
	{
	}

	public void StopSpeechPlayingOnBackground()
	{
	}

	private void ChangeUIWhenChangeSound(int index, bool isOpen, bool isCanStartPlay = true)
	{
	}

	private void CurrentSpeechPlay()
	{
	}

	public void onSocialPlatfomFollowButtonClicked(Transform thisTransform)
	{
	}

	private void openURL()
	{
	}

	public void onRateUsButtonClicked(Transform thisTransform)
	{
	}

	public void onOurStoreVideoButtonClicked(Transform thisTransform)
	{
	}

	private void OurStoreCalled()
	{
	}

	public void onPrintAbleButtonClicked(Transform thisTransform)
	{
	}

	public void onGiphyButtonClicked(Transform thisTransform)
	{
	}

	public void onYoutubeVideoButtonClicked(Transform thisTransform)
	{
	}

	private void InstagramAnimationMove()
	{
	}

	public void OnValueChanged_Scroll(Vector2 velocity)
	{
	}

	private void changebool()
	{
	}

	public void onValueChangesInScroll(Vector2 pos)
	{
	}

	public void OnShopButtonClick(Transform thisGameObject)
	{
	}

	private void UpdateForParentText()
	{
	}
}
