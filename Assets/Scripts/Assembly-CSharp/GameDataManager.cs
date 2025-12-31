using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using UnityEngine;

public class GameDataManager : Singleton<GameDataManager>
{
	[CompilerGenerated]
	private sealed class _003CDoCheckPreviousData_003Ed__30 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameDataManager _003C_003E4__this;

		private int _003CgetLastVersionCode_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CDoCheckPreviousData_003Ed__30(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003COnResetData_003Ed__24 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003COnResetData_003Ed__24(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	public int stickerResetHours;

	public static XDocument xDocUserData;

	public static XDocument StudentData;

	public static int CurrentGameVersionCode;

	[HideInInspector]
	private bool _IsRateUsFlowEnable;

	public static Dictionary<string, string> dictBundleOldNewName;

	public int CurrentAPIVersion;

	private static string _GetPersistent;

	private XElement oldData;

	public bool IsRateUsFlowEnable => false;

	public bool IsNativeShareEnable => false;

	public static string persistentDataPath => null;

	public static event Action OnLoadUser
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void OnEnable()
	{
	}

	private static int getSDKInt()
	{
		return 0;
	}

	private static string getSDKVersionString()
	{
		return null;
	}

	private void OnDownloadAssetBundle(AssetBundle bundle)
	{
	}

	private void OnDisable()
	{
	}

	private void OnEditUserDetails(string newXmlName, string OldXmlName)
	{
	}

	private void CheckForLastOpenedDate()
	{
	}

	[IteratorStateMachine(typeof(_003COnResetData_003Ed__24))]
	private IEnumerator OnResetData()
	{
		return null;
	}

	private void DeleteOldData(string user)
	{
	}

	private void InUserDeleteThisElements(string FileName, string ElementName)
	{
	}

	private DateTime GetCurrentDateTime()
	{
		return default(DateTime);
	}

	public void OnLoadUserData()
	{
	}

	private void CopyOldDataToNewXMl(string FileName, string OldElementToAdd, string NewElementToAdd)
	{
	}

	[IteratorStateMachine(typeof(_003CDoCheckPreviousData_003Ed__30))]
	private IEnumerator DoCheckPreviousData()
	{
		return null;
	}

	private void UpdateStickersParentForNewFlow(string FileName, bool IsCurrentFile = false)
	{
	}

	private void AddShowGameplayHintElement(string FileName, string NewElementToAdd, bool IsCurrentFile = false)
	{
	}

	private void AddNewJigsawPuzzleElement21_30(string FileName, bool IsCurrentFile = false)
	{
	}

	private void PuzzleCategoryAddNewImage(string FileName, string mainElementName, string bundleName, string subPrefix, int bundlesCount, bool IsCurrentFile)
	{
	}

	private void AddNewImageIntoSpecificBundle(string FileName, string mainElementName, string bundleName, string subPrefix, int imgCountStart, int imgCountEnd, bool IsCurrentFile)
	{
	}

	private void AddShapePuzzleModeEntryWithJigsawPuzzle(string FileName, string mainElementName, string bundleName, string subPrefix, int bundlesCount, bool IsCurrentFile)
	{
	}

	private void AddIsPlayedTagEntry(string FileName, string mainElementName, string bundleName, string subPrefix, int bundlesCount, bool IsCurrentFile)
	{
	}

	private void IosPrefixNameReplace(string FileName, string mainElementName, bool IsCurrentFile)
	{
	}

	private void RealPuzzleCategoryUpdates(string FileName, string mainElementName, string bundleName, string subPrefix, int bundlesCount, bool IsCurrentFile)
	{
	}

	private string GetCategoryUpdateAttributeValue(XElement oldData, string bundleName, string imageName, string attName)
	{
		return null;
	}

	private int GetImageCount(string bundleName)
	{
		return 0;
	}

	public void UpdateReportDataForNewCategory(string FileName, bool IsCurrentFile)
	{
	}

	private void RealTimeImageNewModesDetails(string FileName, bool IsCurrentFile = false)
	{
	}

	private void ImageNDifficultyNewModesDetails(string FileName, bool IsCurrentFile = false)
	{
	}

	private void AddNewRealPuzzleInXML(string bundleName, List<string> lstElementName, string FileName, bool IsCurrentFile = false, bool isRealJigsawMode = true)
	{
	}

	private void OnCheckOldPrefs()
	{
	}

	private void IsPlayerPrefs(string Key, bool ISString = false)
	{
	}

	private void IsJigsawPrefs(string Key, string AttributeName)
	{
	}

	public void SetPrefsValue(string PrefsName, string Value)
	{
	}

	public static int GetPrefsValueInt(string PrefsName, int DefaultValue = 0)
	{
		return 0;
	}

	public static string GetPrefsValueString(string PrefsName, string DefaultValue = "")
	{
		return null;
	}

	public static string GetJigsawProgress(string mainElementName, string elementName, string PrefsName, string attributeName, string DefaultValue = "")
	{
		return null;
	}

	public static string NewTagStatus(string mainElementName, string elementName, string PrefsName, string attributeName, string DefaultValue = "")
	{
		return null;
	}

	public void SetJigsawProgress(string mainElementName, string elementName, string PrefsName, string Attribute, string Value)
	{
	}

	public static string GetRealJigsawProgress(string mainElementName, string elementName, string PrefsName, string attributeName, string DefaultValue = "")
	{
		return null;
	}

	public static string SetNewTagRealJigsawProgress(string mainElementName, string elementName, string PrefsName, string attributeName, string DefaultValue = "")
	{
		return null;
	}

	public void SetRealJigsawProgress(string mainElementName, string elementName, string PrefsName, string Attribute, string Value)
	{
	}

	public void OnCreatDefaultStudentFile()
	{
	}

	public void LoadCurrentStudentData()
	{
	}

	private void OnFireLoadUserEvent()
	{
	}

	private void ResetIsChangeUserCalled()
	{
	}

	public void CreateNewStudent(string FileName)
	{
	}

	public bool CreateDataXML(string path, string fileName, bool doOverrightForced, string DefaultFileName = "Child 1")
	{
		return false;
	}

	private void OnSetOldReportDataToNew(XDocument xdoc)
	{
	}

	public void SaveStudentData()
	{
	}

	public void SaveUserData()
	{
	}

	public void OnWriteReportData(string Equation, string ModeName, int Retry, string SubMode)
	{
	}

	public void OnDeleteXml(string FileName)
	{
	}

	public void LoadFirstUserAfterDeleteSelected(string UserName)
	{
	}

	public int CheckUsersCount()
	{
		return 0;
	}

	public bool IsStudentAddAlready(string EnterName)
	{
		return false;
	}

	public void ToSetBoolValuesOfUsers()
	{
	}

	public static List<string> LoadCreatedUserDataFromAddUser()
	{
		return null;
	}

	public void OnAddNewUser(string StudentName, bool IsCurrentActive = false)
	{
	}

	private void OnDestroy()
	{
	}

	private void AddNewPrefference(string FileName, string NewElementToAdd, string attirbuteToAdd_1, string valueOfAttribute_1, string attirbuteToAdd_2, string valueOfAttribute_2, bool IsCurrentFile = false)
	{
	}
}
