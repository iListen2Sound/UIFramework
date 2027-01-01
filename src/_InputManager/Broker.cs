using MelonLoader;
using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using System.Linq;
using Tomlet;
using Tomlet.Models;
using UnityEngine;
using TerraFX.Interop.Windows;

//using UnityEngine.XR;

//using static RumbleModdingAPI.RMAPI.GameObjects;

namespace UIFramework.InputManager;

internal static class Broker
{
	internal static InputActionMap ButtonSources = new("VRInputSources");

	internal const string LCONTROL = "<XRController>{LeftHand}/";
	internal const string RCONTROL = "<XRController>{RightHand}/";

	internal const string STEAMFRAME = "Frame";
	internal const string INDEX = "Index";
	internal const string QUEST = "Quest";

	static string pressPoint = "press(pressPoint=0.25)";


	static InputAction LSystem = ButtonSources.AddAction("LSystem", InputActionType.Button, LCONTROL + "{SystemButton}");
	static InputAction RSystem = ButtonSources.AddAction("RSystem", InputActionType.Button, RCONTROL + "{SystemButton}");

	static InputAction LMenu = ButtonSources.AddAction("LMenu", InputActionType.Button, LCONTROL + "{MenuButton}");
	static InputAction RMenu = ButtonSources.AddAction("RMenu", InputActionType.Button, RCONTROL + "{MenuButton}");

	static InputAction LPrimary = ButtonSources.AddAction("LPrimary", InputActionType.Button, LCONTROL + "{PrimaryButton}");
	static InputAction RPrimary = ButtonSources.AddAction("RPrimary", InputActionType.Button, RCONTROL + "{PrimaryButton}");

	static InputAction LSecondary = ButtonSources.AddAction("LSecondary", InputActionType.Button, LCONTROL + "{SecondaryButton}");
	static InputAction RSecondary = ButtonSources.AddAction("RSecondary", InputActionType.Button, RCONTROL + "{SecondaryButton}");

	static InputAction LOutside = ButtonSources.AddAction("LOutside", InputActionType.Button, LCONTROL + "{FaceButtonOutside}");
	static InputAction ROutside = ButtonSources.AddAction("ROutside", InputActionType.Button, RCONTROL + "{FaceButtonOutside}");

	static InputAction LTop = ButtonSources.AddAction("LTop", InputActionType.Button, LCONTROL + "{FaceButtonTop}");
	static InputAction RTop = ButtonSources.AddAction("RTop", InputActionType.Button, RCONTROL + "{FaceButtonTop}");

	static InputAction LGrip = ButtonSources.AddAction("LGrip", InputActionType.Button, LCONTROL + "{Grip}", pressPoint); //Match steam frame controller default press point
	static InputAction RGrip = ButtonSources.AddAction("RGrip", InputActionType.Button, RCONTROL + "{Grip}", pressPoint);

	static InputAction LGripButton = ButtonSources.AddAction("LGripClick", InputActionType.Button, LCONTROL + "{GripButton}");
	static InputAction RGripButton = ButtonSources.AddAction("RGripClick", InputActionType.Button, RCONTROL + "{GripButton}");

	static InputAction LTrigger = ButtonSources.AddAction("LTrigger", InputActionType.Button, LCONTROL + "{Trigger}", pressPoint);
	static InputAction RTrigger = ButtonSources.AddAction("RTrigger", InputActionType.Button, RCONTROL + "{Trigger}", pressPoint);

	static InputAction LTriggerButton = ButtonSources.AddAction("LTriggerClick", InputActionType.Button, LCONTROL + "{TriggerButton}");
	static InputAction RTriggerButton = ButtonSources.AddAction("RTriggerClick", InputActionType.Button, RCONTROL + "{TriggerButton}");

	static InputAction LBumper = ButtonSources.AddAction("LBumper", InputActionType.Button, LCONTROL + "{ShoulderButton}");
	static InputAction RBumper = ButtonSources.AddAction("RBumper", InputActionType.Button, RCONTROL + "{ShoulderButton}");

	static InputAction LStick = ButtonSources.AddAction("LStick", InputActionType.Button, LCONTROL + "{Primary2DAxisClick}");
	static InputAction RStick = ButtonSources.AddAction("RStick", InputActionType.Button, RCONTROL + "{Primary2DAxisClick}");

	static InputAction LTrackpad = ButtonSources.AddAction("LTrackpad", InputActionType.Button, LCONTROL + "{Secondary2DAxisForce}", pressPoint);
	static InputAction RTrackpad = ButtonSources.AddAction("RTrackpad", InputActionType.Button, RCONTROL + "{Secondary2DAxisForce}", pressPoint);

	static InputAction LGripForce = ButtonSources.AddAction("LGripForce", InputActionType.Button, LCONTROL + "{GripForce}", pressPoint);
	static InputAction RGripForce = ButtonSources.AddAction("RGripForce", InputActionType.Button, RCONTROL + "{GripForce}", pressPoint);



	internal static Dictionary<InputFlags, BrokeredInput> InputDict = new();

	internal static void Initialize()
	{
		foreach (InputAction action in ButtonSources.actions)
		{
			try
			{
				//InputDict.Add(new BrokeredInput(action));
				BrokeredInput brokered = new(action);
				InputDict[brokered.Input] = brokered;

			}
			catch (Exception ex)
			{
				Debug.Log($"Error creating brokered input for action {action.name}: \n{ex.Message}", false, 2);
			}
		}

		Core.LoaderLoad += () => ButtonSources.Enable();//Loader disables actionmap when it loads.

	}



}