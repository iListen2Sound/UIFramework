
using MelonLoader;
using System.Collections;
using System.Diagnostics;
using UIFramework.Adapters;
using UIFramework.Models;
using UnityEngine;
using UnityEngine.CrashReportHandler;
using UnityEngine.InputSystem;

[assembly: MelonInfo(typeof(UIFramework.Core), UIFramework.BuildInfo.Name, UIFramework.BuildInfo.Version, UIFramework.BuildInfo.Author)]
[assembly: MelonGame("Buckethead Entertainment", "RUMBLE")]
[assembly: MelonColor(255, 255, 255, 255)]
[assembly: MelonAuthorColor(255, 255, 255, 255)]


namespace UIFramework
{
	/// <summary></summary>
	public static class BuildInfo
	{
		/// <summary></summary>
		public const string Name = "UIFramework";
		/// <summary></summary>
		public const string Author = "Reverb && Spice";
		/// <summary></summary>
		public const string Version = "0.10.3";
	}


	/// <summary>
	///
	/// </summary>
	public class Core : MelonMod
	{
		internal static Core CoreInstance;

		internal string CurrentScene = "";



#pragma warning disable CS1591
		public override void OnInitializeMelon()
		{

			CoreInstance = this;
			LoggerInstance.Msg("Initialized.");

			UIFManager.Init();
			

		}
		public override void OnLateInitializeMelon()
		{
			CrashReportHandler.enableCaptureExceptions = false;
		}

		public override void OnUpdate()
		{
			LifeCycleManager.CallUpdate();


		}
		

	

		#region Baumritter-generated
		//VR input variables
		

		
		#endregion



		

		public override void OnSceneWasLoaded(int buildIndex, string sceneName)
		{
			LifeCycleManager.CallSceneLoaded(buildIndex, sceneName);

			Debug.Log($"Current buildIndex = {buildIndex} was loaded. sceneName = {sceneName}", true);

			

		}
#pragma warning restore CS1591





		private void SinglesaveClick()
		{
			Debug.Log("Clicked Single Save Button");
		}
	}
	[AttributeUsage(AttributeTargets.Assembly)]
	public class UIInfoAttribute : Attribute
	{
		public string DisplayName { get; }

		public UIInfoAttribute(string displayName)
		{
			DisplayName = displayName;
		}
	}
}