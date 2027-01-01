
using MelonLoader;
using System.Collections;
using System.Diagnostics;
using UIFramework.Adapters;
using UIFramework.Models;
using UnityEngine;
using UnityEngine.CrashReportHandler;
using UnityEngine.InputSystem;
namespace UIFramework;

internal static class UIFManager
{
	internal static string CurrentScene = "";
	internal static bool isFirstLoad = true;
	internal static GameObject ModUIWindow;
	internal static bool lastModUIState = false;

	internal static Stopwatch displayTime = new();

	internal static bool UserUsedVRToggle = false;

	internal static int inactiveTimeLimit => (Preferences.InactivityTimeout?.Value * 1000) ?? 30000;

	static bool disableTimeout;
	internal static void Init()
	{
		Core.SceneLoaded += OnSceneLoad;
		Core.FirstGymLoad += FirstLoad;

		rightGrip.AddBinding("<XRController>{RightHand}/Trigger");
		rightPrimary.AddBinding("<XRController>{RightHand}/primaryButton");
		leftGrip.AddBinding("<XRController>{LeftHand}/Trigger");
		leftPrimary.AddBinding("<XRController>{LeftHand}/primaryButton");
		map.Enable();

		Prefabs.LoadAssetBundle();
		BuildUI();
		Core.Updated += OnUpdate;
		
		string[] args = Environment.GetCommandLineArgs();
		Debug.Log($"args: {string.Join(", ", args)}", true);
		if (args.Contains("-NoUIFTimeout"))
		{
			disableTimeout = true;
			Debug.Warning("UIFramework: Inactivity Timeout Disabled");
		}
	}

	internal static void FirstLoad()
	{
		MelonCoroutines.Start(FindModUI());
	}

	public static IEnumerator FindModUI()
	{
		yield return null;
		GameObject uiObject = GameObject.Find("Game CoreInstance/UI");
		GameObject modUiWindow = uiObject?.transform?.Find("Mod_Setting_UI")?.gameObject;
		ModUIWindow = modUiWindow ?? null;
	}

	internal static void OnSceneLoad(int buildIndex, string sceneName)
	{
		if (Core.FirstLoad)
		{
			if (UI.MainWindow.activeSelf)
			{
				UI.MainWindow.SetActive(!Preferences.AutoHideOnSceneLoad.Value);
				if (Preferences.HijackModUI.Value && (ModUIWindow?.activeSelf ?? false))
					ModUIWindow?.SetActive(!(Preferences.AutoHideOnSceneLoad.Value));
			}
			Preferences.DemoString.Value = CurrentScene;
		}
	}

	internal static void OnUpdate()
	{
		UiToggleInputCheck();

		if (Core.FirstLoad)
			return;
		//Debug.DiffLog($"UI is Visible {UI.IsVisible}",true);
		ActivityCheck();
	}
	#region userinteraction
	/// <summary>
	/// Run OnUpdate. Check if the inputs for toggling the UI have been pressed.
	/// </summary>
	private static void UiToggleInputCheck()
	{
		Keyboard keyboard = Keyboard.current;

		//if (Input.GetKeyDown(KeyCode.F9) && (Preferences.ToggleSettings.Value is ToggleOptions.Keyboard or ToggleOptions.KeyAndVR))
		if(keyboard != null && keyboard.f9Key.wasPressedThisFrame && (Preferences.ToggleSettings.Value is ToggleOptions.Keyboard or ToggleOptions.KeyAndVR))
		{
			MelonCoroutines.Start(InputToggled(false));
		}
		else if (VRActivationAction() && (Preferences.ToggleSettings.Value is ToggleOptions.VR or ToggleOptions.KeyAndVR))
		{
			MelonCoroutines.Start(InputToggled(true));
		}

		//Listen for F10 key to record if ModUI is open or closed.
		//if (Input.GetKeyDown(KeyCode.F10))
		if(keyboard != null && keyboard.f10Key.wasPressedThisFrame)
		{
			MelonCoroutines.Start(SyncModUIState());
		}
	}
	/// <summary>
	/// Runs after mod UI keyboard Toggle to make sure lastModUIState variable is correct
	/// </summary>
	/// <returns></returns>
	private static IEnumerator SyncModUIState()
	{
		yield return null;
		lastModUIState = ModUIWindow?.activeSelf ?? false;
	}

	private static InputActionMap map = new("Tha Map");
	private static InputAction rightGrip = map.AddAction("Right Trigger");
	private static InputAction rightPrimary = map.AddAction("Right Primary");
	private static InputAction leftGrip = map.AddAction("Left Trigger");
	private static InputAction leftPrimary = map.AddAction("Left Primary");
	private static bool VRButtonsPressed = false;
	/// <summary>
	/// Checks if activation by VR input has been pressed
	/// </summary>
	/// <returns></returns>
	/// <remarks>
	/// Code yoinked from Baumritter's ModUI
	/// </remarks>
	private static bool VRActivationAction()
	{
		if (isFirstLoad)
			return false;
		if (!Preferences.VrInputToggle.Value)
			return false;
		float High = 0.9f;
		float Low = 0.1f;
		float tRightDepress = rightGrip.ReadValue<float>();
		float pRightPress = rightPrimary.ReadValue<float>();
		float tLeftDepress = leftGrip.ReadValue<float>();
		float pLeftPress = rightPrimary.ReadValue<float>();

		/*			Debug.DiffLog($"TR: {tRightDepress}\n" +
						$"PR: {pRightPress}\n" +
						$"TL: {tLeftDepress}\n" +
						$"PL: {pLeftPress}", true);*/



		if (tRightDepress >= High && pRightPress >= High && tLeftDepress >= High && pLeftPress >= High && !VRButtonsPressed)
		{
			VRButtonsPressed = true;
			return true;
		}
		if (tRightDepress <= Low && pRightPress <= Low && tLeftDepress <= Low && pLeftPress <= Low && VRButtonsPressed)
		{
			VRButtonsPressed = false;
		}
		return false;

	}

	private static void ActivityCheck()
	{
		//Stop and reset stopwatch if user has interacted with mouse or keyboard
		if (UserInteracted())
		{
			if (displayTime.IsRunning)
			{
				UI.Unfade();
				displayTime.Reset();
				displayTime.Stop();
			}


		}
		//Start stopwatch if user stopped interacting
		else
		{
			if(disableTimeout)
			{
				return;
			}
			if (!displayTime.IsRunning)
				displayTime.Start();
		}
		AutoHideCheck();
		FadeCheck();
		if (!isFirstLoad)
		{
		}
	}

	private static bool UserInteracted()
	{
		if (UserUsedVRToggle)
		{
			UserUsedVRToggle = false;
			return true;
		}
		if (Mouse.current != null)
		{
			Vector2 delta = Mouse.current.delta.ReadValue();
			if (delta.sqrMagnitude > 0)
			{
				//DiffLog("Interaction Detected", true);
				return true;
			}
		}

		if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
		{
			//DiffLog("Interaction Detected", true);
			return true;
		}
		//DiffLog("No Interaction Detected", true);
		return false;
	}

	private static void AutoHideCheck()
	{
		//Don't proceed if Autohide preference is set to false or null
		//Don't proceed if UI is inactive. Reset stopwatch if running
		if (!UI.MainWindow.activeSelf || Preferences.InactivityTimeout.Value <= 0)
		{
			return;
		}


		//Once user hasn't interacted with mouse or keyboard abev the inactive time limit, hide the UI window
		if (displayTime.ElapsedMilliseconds >= inactiveTimeLimit)
		{
			UI.MainWindow.SetActive(false);
			if (Preferences.HijackModUI.Value)
			{
				ModUIWindow?.SetActive(false);
				displayTime.Reset();
				displayTime.Stop();
			}
		}

	}

	private static void FadeCheck()
	{
		if (Preferences.FadeTimer.Value <= 0)
		{
			return;
		}
		if (displayTime.ElapsedMilliseconds > Preferences.FadeTimer.Value * 1000)
		{
			UI.Fade();
		}
	}


	/// <summary>
	/// The actual coroutine that toggles the UI. Has to be in a coroutine to allow for a delay if ModUI is present.
	/// If ModUI is present, it matches UI Framework with ModUI.
	/// A delay is needed to make sure ModUI's new state has been apllied first before it's copied
	/// </summary>
	/// <param name="matchModUI"></param>
	/// <returns></returns>
	/// <remarks>This is for ModUI Compatibility. If ModUI is installed, it ensures that UI Framework and ModUI always stay in sync</remarks>
	private static IEnumerator InputToggled(bool matchModUI)
	{
		Prefabs.UIFGameObjects.SetActive(true);
		if (CurrentScene == "loader")
		{
			//Debug.Warning("UIFramework does not work in the loader. Please finish calibrating.");
			//yield break;
		}
		// matchModUI is true if user activated via VR input because that it means to check if ModUI has also toggled itself and to match that if it did. If it didn't then toggle UI Framework independently.
		//set UserUsedVRToggle to true if using VR toggle as activity indicator.
		if (matchModUI && ModUIWindow is null)
		{
			UserUsedVRToggle = true;
		}
		UI.Unfade();
		displayTime.Reset();
		if (ModUIWindow is not null && matchModUI)
		{

			// If ModUI is present, give a delay to see if ModUI has changed states. 
			yield return new WaitForSeconds(0.04f);
			//save the current state of UI Framework
			bool uifPrevState = UI.MainWindow.activeSelf;

			//Check if ModUI's state has changed since it was last recorded. If it has not, assume ModUI doesn't have a VR Toggle on and toggle UI Framework's state independently of ModUI. 
			if (ModUIWindow.activeSelf == lastModUIState)
			{
				UI.MainWindow.SetActive(!uifPrevState);
			}
			//If it did change, match UI Framework's state to ModUI's state.
			else
			{
				UI.MainWindow.SetActive(ModUIWindow.activeSelf);
			}
			//save the current state of ModUI as the lastState for the next check
			lastModUIState = ModUIWindow.activeSelf;
		}
		else
		{
			UI.MainWindow.SetActive(!UI.MainWindow.activeSelf);
		}


		UI.MainWindow.GetComponent<WindowCoordinator>().DragHandle.ClampToBounds();
	}
	#endregion

	internal static void BuildUI()
	{
		Preferences.InitializePrefs();
		MelonModel MyModel;

		//Show extra categories if debug mode is enabled

		MyModel = UI.RegisterMelon(Core.CoreInstance, Preferences.CatUIFramework, Preferences.Demo, Preferences.Experimental, Preferences.TestBooleans, Preferences.TestEmptyDisplayName);
		MelonCategoryModel tester = (MelonCategoryModel)MyModel.GetSubmodel(Preferences.TestBooleans.Identifier);



		UI.InitializeUIObjects();
		UI.MainWindow.SetActive(false);
		UI.BuildUI();

	}
}