using MelonLoader;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using System.Linq;
using Tomlet;
using Tomlet.Models;
using UnityEngine;

//using UnityEngine.XR;

//using static RumbleModdingAPI.RMAPI.GameObjects;

namespace UIFramework.InputBroker;

internal static class ComboResolver
{

	static InputActionMap BinaryActionMap = new("VR");

	static InputAction LPrimary = BinaryActionMap.AddAction("LPrimary", InputActionType.Button, "<XRController>{LeftHand}/{PrimaryButton}");
	static InputAction RPrimary = BinaryActionMap.AddAction("RPrimary", InputActionType.Button, "<XRController>{RightHand}/{PrimaryButton}");

	static InputAction LSecondary = BinaryActionMap.AddAction("LSecondary", InputActionType.Button, "<XRController>{LeftHand}/{SecondaryButton}");
	static InputAction RSecondary = BinaryActionMap.AddAction("RSecondary", InputActionType.Button, "<XRController>{RightHand}/{SecondaryButton}");

	static InputAction LOutside = BinaryActionMap.AddAction("LOutside", InputActionType.Button, "<XRController>{LeftHand}/{FaceButtonOutside}");
	static InputAction ROutside = BinaryActionMap.AddAction("ROutside", InputActionType.Button, "<XRController>{RightHand}/{FaceButtonOutside}");

	static InputAction LTop = BinaryActionMap.AddAction("LTop", InputActionType.Button, "<XRController>{LeftHand}/{FaceButtonTop}");
	static InputAction RTop = BinaryActionMap.AddAction("RTop", InputActionType.Button, "<XRController>{RightHand}/{FaceButtonTop}");

	static InputAction LGrip = BinaryActionMap.AddAction("LGrip", InputActionType.Button, "<XRController>{LeftHand}/{Grip}", "press(pressPoint=0.25)"); //Match steam frame controller default press point
	static InputAction RGrip = BinaryActionMap.AddAction("RGrip", InputActionType.Button, "<XRController>{RightHand}/{Grip}", "press(pressPoint=0.25)");

	static InputAction LGripButton = BinaryActionMap.AddAction("LGripClick", InputActionType.Button, "<XRController>{LeftHand}/{GripButton}");
	static InputAction RGripButton = BinaryActionMap.AddAction("RGripClick", InputActionType.Button, "<XRController>{RightHand}/{GripButton}");

	static InputAction LTrigger = BinaryActionMap.AddAction("LTrigger", InputActionType.Button, "<XRController>{LeftHand}/{Trigger}", "press(pressPoint=0.25)");
	static InputAction RTrigger = BinaryActionMap.AddAction("RTrigger", InputActionType.Button, "<XRController>{RightHand}/{Trigger}", "press(pressPoint=0.25)");

	static InputAction LTriggerButton = BinaryActionMap.AddAction("LTriggerClick", InputActionType.Button, "<XRController>{LeftHand}/{TriggerButton}");
	static InputAction RTriggerButton = BinaryActionMap.AddAction("RTriggerClick", InputActionType.Button, "<XRController>{RightHand}/{TriggerButton}");

	static InputAction LBumper = BinaryActionMap.AddAction("LBumper", InputActionType.Button, "<XRController>{LeftHand}/{ShoulderButton}");
	static InputAction RBumper = BinaryActionMap.AddAction("RBumper", InputActionType.Button, "<XRController>{RightHand}/{ShoulderButton}");

	static InputAction LStick = BinaryActionMap.AddAction("LStick", InputActionType.Button, "<XRController>{LeftHand}/{Primary2DAxisClick}");
	static InputAction RStick = BinaryActionMap.AddAction("RStick", InputActionType.Button, "<XRController>{RightHand}/{Primary2DAxisClick}");

	static InputAction LMenu = BinaryActionMap.AddAction("LMenu", InputActionType.Button, "<XRController>{LeftHand}/{MenuButton}");
	static InputAction RMenu = BinaryActionMap.AddAction("RMenu", InputActionType.Button, "<XRController>{RightHand}/{MenuButton}");

	static InputAction LSystem = BinaryActionMap.AddAction("LSystem", InputActionType.Button, "<XRController>{LeftHand}/{SystemButton}");
	static InputAction RSystem = BinaryActionMap.AddAction("RSystem", InputActionType.Button, "<XRController>{RightHand}/{SystemButton}");









	internal static void Initialize()
	{
		Core.SceneLoaded += SceneLoaded;
		Core.Updated += Update;
		Core.LoaderLoad += FirstLoad;


		RegisterTomletMapper();
	}

	private static void RegisterTomletMapper()
	{
		TomletMain.RegisterMapper<ComboComponents>(SerializeCombo, ParseCombo);
	}
	private static TomlValue SerializeCombo(ComboComponents flags)
	{
		return new TomlString(flags.ToString());
	}
	private static ComboComponents ParseCombo(TomlValue tomlValue)
	{
		if (tomlValue is TomlString tomlStr && Enum.TryParse<ComboComponents>(tomlStr.Value, out var result))
			return result;
		throw new ArgumentException("Invalid ComboComponents value");
	}

	internal static void SceneLoaded(int buildIndex, string sceneName)
	{
	}

	internal static void FirstLoad()
	{
		GetControlSurfaces();
		BinaryActionMap.Enable();

		Debug.Log("\n\t\t BinaryActionMap enabled. Resolved binding paths: ");
		foreach (InputAction action in BinaryActionMap.actions)
		{
			foreach (var control in action.controls)
			{
				Debug.Log(
					$"Resolved: {control.path}"
				);
			}
		}
		//BinaryActionMap.add_actionTriggered(new System.Action<InputAction.CallbackContext>(OnActionMapTriggered));

	}
	internal static void GetControlSurfaces()
	{
		/*if(SoundBytes2.CurrentScene != "Gym")
		{
			Debug.Log($"Current scene is not Gym, skipping device polling.");
			return;
		}

		A.AddBinding("<Gamepad>/buttonSouth");
		A.Enable();

		Debug.Log("Polling devices: ");
		foreach (var device in InputSystem.devices)
		{
			if (!device.name.Contains("SteamFrameController"))
				continue;

			Debug.Log($"Usages in {device.displayName}:");
			foreach (var usage in device.usages)
			{
				Debug.Log($"\tUsage: {usage.ToString()}");
			}
		}
		Debug.Log("Finished polling devices.");*/

		foreach (var device in InputSystem.devices)
		{
			string hand = "";
			if (device.usages.Contains(CommonUsages.LeftHand))
			{
				hand = "Left Hand";
			}
			else if (device.usages.Contains(CommonUsages.RightHand))
			{
				hand = "Right Hand";
			}
			else
			{
				hand = "Unknown Hand";
			}
			Debug.Log($"\n\t\t\tDevice: {hand} {device.displayName} | Class: {device.description.deviceClass}| Layout: {device.layout} | is XR Controller: {InputSystem.IsFirstLayoutBasedOnSecond(device.layout, "XRController")} ");

			//if (!InputSystem.IsFirstLayoutBasedOnSecond(device.layout, "XRController"))
			//	continue;


			foreach (var control in device.allControls)
			{
				try
				{
						Debug.Log(
						$"\t{control.name} | {control.usages[0].ToString()} | {control.path} | {control.layout}"
					);
					if (control.usages.Count > 1)
					{
						Debug.Log($"\t\tAll Usages: ");
						foreach (var usage in control.usages)
						{
							Debug.Log($"\t\t\t{usage.ToString()}");
						}
					}
				}
				catch (Exception ex)
				{
					Debug.Log($"\t{control.name} | | {control.path} | {control.layout}");
				}
			}
		}
	}



	internal static void Update()
	{

		PollInputs();

	}


	internal static void PollInputs()
	{
		foreach (InputAction action in BinaryActionMap.actions)
		{
			if (action.WasPressedThisFrame())
			{
				Debug.Log($"Input Action Triggered: {action.name}");
			}
		}

	}
}