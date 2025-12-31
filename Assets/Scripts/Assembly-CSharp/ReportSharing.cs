public class ReportSharing : Singleton<ReportSharing>
{
	private struct SocialSharingStruct
	{
		public string text;
	}

	private string selectedSharingOption;

	private bool IsAppInstalled;

	private string GeneralShareText;

	private string gameLink;

	private const string GmailSubject = "Free educational game for kids - thought you would like it!";

	public void CallingSharingReport()
	{
	}

	private void onNativeShare(string ApplicationName)
	{
	}

	private void onAndroidShare(string ApplicationName)
	{
	}

	public void GeneralShare()
	{
	}

	private void ShareData(string PackageName, string Message)
	{
	}
}
