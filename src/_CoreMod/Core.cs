
using MelonLoader;
using System.Collections;
using System.Diagnostics;
using UIFramework.Adapters;
using UIFramework.InputManager;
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
		public const string Version = "0.11.0";
	}


	/// <summary>
	///
	/// </summary>
	public class Core : MelonMod
	{
		internal static Core CoreInstance;

		internal static string[] args;


#pragma warning disable CS1591
		public override void OnInitializeMelon()
		{

			args = Environment.GetCommandLineArgs();
			CoreInstance = this;
			LoggerInstance.Msg("Initialized.");
			//InputManager.TesterClass.Initialize(); //Initialize before UIFManager due to Tomlet registration
			InputManager.Broker.Initialize();
			//TesterClass.Initialize();
			UIFManager.Init();

		}
		public override void OnLateInitializeMelon()
		{
			CrashReportHandler.enableCaptureExceptions = false;
		}

		public override void OnUpdate()
		{
			CallUpdate();
		}
		public override void OnSceneWasLoaded(int buildIndex, string sceneName)
		{
			CallSceneLoaded(buildIndex, sceneName);

			Debug.Log($"Current buildIndex = {buildIndex} was loaded. sceneName = {sceneName}", true);
		}
#pragma warning restore CS1591


	
		internal static string CurrentScene {get; private set;} 
		internal static Action<int, string> SceneLoaded;
		internal static void CallSceneLoaded(int buildIndex, string sceneName)
		{
			CurrentScene = sceneName.ToNormal();
			if(sceneName == "Gym")
			{
				CallFirstGymLoad();
			}
			if(sceneName =="Loader")
			{
				CallLoaderLoad();
			}
			foreach (Action<int, string> subscriber in SceneLoaded?.GetInvocationList() ?? Array.Empty<Action<int, string>>())
			{
				try
				{
					subscriber.Invoke(buildIndex, sceneName);
				}
				catch (Exception ex)
				{
					Debug.Log($"Lifecycle.SceneLoaded: Error invoking subscriber {subscriber.Method.Name}: {ex}");
				}
			}
		}

		internal static Action LoaderLoad;
		internal static void CallLoaderLoad()
		{
			foreach (Action subscriber in LoaderLoad?.GetInvocationList() ?? Array.Empty<Action>())
			{
				try
				{
					subscriber.Invoke();
				}
				catch (Exception ex)
				{
					Debug.Log($"Lifecycle.LoaderLoad: Error invoking subscriber {subscriber.Method.Name}: {ex}");
				}
			}
		}

		internal static bool FirstLoad { get; private set; } = true;
		internal static Action FirstGymLoad;

		internal static void CallFirstGymLoad()
		{
			if (!FirstLoad)
			{
				Debug.Log("Lifecycle.CallFirstGymLoad: FirstLoad is false, skipping invocation.", true);
				return;
			}
			

			foreach (Action subscriber in FirstGymLoad?.GetInvocationList() ?? Array.Empty<Action>())
			{
				try
				{
					subscriber.Invoke();
				}
				catch (Exception ex)
				{
					Debug.Log($"Lifecycle.FirstGymLoad: Error invoking subscriber {subscriber.Method.Name}: {ex}");
				}
			}
			FirstLoad = false;

		}

		internal static Action Updated;
		internal static void CallUpdate()
		{
			foreach (Action subscriber in Updated?.GetInvocationList() ?? Array.Empty<Action>	())
			{
				try
				{
					subscriber.Invoke();
				}
				catch (Exception ex)
				{
					Debug.Log($"Lifecycle.Updated: Error invoking subscriber {subscriber.Method.Name}: {ex}");
				}
			}
		}

		
		internal static Action Unloaded;
		internal static void CallUnloaded()
		{
			foreach (Action subscriber in Unloaded?.GetInvocationList() ?? Array.Empty<Action>())
			{
				try
				{
					subscriber.Invoke();
				}
				catch (Exception ex)
				{
					Debug.Log($"Lifecycle.Unloaded: Error invoking subscriber {subscriber.Method.Name}: {ex}");
				}
			}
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