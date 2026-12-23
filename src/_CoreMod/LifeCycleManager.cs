using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UIFramework;

internal static class LifeCycleManager
{
	/*	internal static Action Initialize;
		internal static void CallInitialize()
		{
			foreach(Action subscriber in Initialize.GetInvocationList())
			{
				try
				{
					subscriber.Invoke();
				}
				catch (Exception ex)
				{
					Debug.Log($"Lifecycle.Initialize: Error invoking subscriber {subscriber.Method.Name}: {ex}");
				}
			}
		}*/
	

	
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

	internal static bool FirstLoad { get; private set; } = true;
	internal static Action FirstGymLoad;

	internal static void CallFirstGymLoad()
	{
		if (!FirstLoad)
		{
			Debug.Log("Lifecycle.CallFirstGymLoad: FirstLoad is false, skipping invocation.");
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
}
