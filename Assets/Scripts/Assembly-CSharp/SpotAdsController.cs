using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

public class SpotAdsController : Singleton<SpotAdsController>
{
	public class SpotAdsClass
	{
		public string ApplicationName { get; set; }

		public string GooglePackageName { get; set; }

		public string IOSPackageName { get; set; }

		public string AmazonPackageName { get; set; }

		public string WindowsPackageName { get; set; }

		public string macPackageName { get; set; }

		public bool isApplicationInstall { get; set; }

		public SpotAdsClass(string _ApplicationName, string _GooglePackageName, string _iosPackagename, string _amazonPackageName, string _windowsPackageName, string _macPackageName)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public string ApplicationName;

		internal bool _003COpenApplicationInDevice_003Eb__0(SpotAdsClass f)
		{
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003COpenApplicationInDevice_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string ApplicationName;

		public float delay;

		public SpotAdsController _003C_003E4__this;

		private _003C_003Ec__DisplayClass4_0 _003C_003E8__1;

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
		public _003COpenApplicationInDevice_003Ed__4(int _003C_003E1__state)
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

	private List<SpotAdsClass> lstSpotAdsDisplay;

	private void Start()
	{
	}

	public bool isApplicationInstall(string ApplicationName)
	{
		return false;
	}

	private void onPlayButton(string PackageName)
	{
	}

	[IteratorStateMachine(typeof(_003COpenApplicationInDevice_003Ed__4))]
	public IEnumerator OpenApplicationInDevice(string ApplicationName, float delay = 0f)
	{
		return null;
	}

	private void OpenStore(int NavigateURLIndex)
	{
	}
}
