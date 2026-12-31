using MelonLoader;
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
	
	static InputAction LSystem = ButtonSources.AddAction("LSystem", InputActionType.Button, "<XRController>{LeftHand}/{SystemButton}");
	static InputAction RSystem = ButtonSources.AddAction("RSystem", InputActionType.Button, "<XRController>{RightHand}/{SystemButton}");
	
	static InputAction LMenu = ButtonSources.AddAction("LMenu", InputActionType.Button, "<XRController>{LeftHand}/{MenuButton}");
	static InputAction RMenu = ButtonSources.AddAction("RMenu", InputActionType.Button, "<XRController>{RightHand}/{MenuButton}");	
	
	static InputAction LPrimary = ButtonSources.AddAction("LPrimary", InputActionType.Button, "<XRController>{LeftHand}/{PrimaryButton}");
	static InputAction RPrimary = ButtonSources.AddAction("RPrimary", InputActionType.Button, "<XRController>{RightHand}/{PrimaryButton}");

	static InputAction LSecondary = ButtonSources.AddAction("LSecondary", InputActionType.Button, "<XRController>{LeftHand}/{SecondaryButton}");
	static InputAction RSecondary = ButtonSources.AddAction("RSecondary", InputActionType.Button, "<XRController>{RightHand}/{SecondaryButton}");

	static InputAction LOutside = ButtonSources.AddAction("LOutside", InputActionType.Button, "<XRController>{LeftHand}/{FaceButtonOutside}");
	static InputAction ROutside = ButtonSources.AddAction("ROutside", InputActionType.Button, "<XRController>{RightHand}/{FaceButtonOutside}");

	static InputAction LTop = ButtonSources.AddAction("LTop", InputActionType.Button, "<XRController>{LeftHand}/{FaceButtonTop}");
	static InputAction RTop = ButtonSources.AddAction("RTop", InputActionType.Button, "<XRController>{RightHand}/{FaceButtonTop}");

	static InputAction LGrip = ButtonSources.AddAction("LGrip", InputActionType.Button, "<XRController>{LeftHand}/{Grip}", "press(pressPoint=0.25)"); //Match steam frame controller default press point
	static InputAction RGrip = ButtonSources.AddAction("RGrip", InputActionType.Button, "<XRController>{RightHand}/{Grip}", "press(pressPoint=0.25)");

	static InputAction LGripButton = ButtonSources.AddAction("LGripClick", InputActionType.Button, "<XRController>{LeftHand}/{GripButton}");
	static InputAction RGripButton = ButtonSources.AddAction("RGripClick", InputActionType.Button, "<XRController>{RightHand}/{GripButton}");

	static InputAction LTrigger = ButtonSources.AddAction("LTrigger", InputActionType.Button, "<XRController>{LeftHand}/{Trigger}", "press(pressPoint=0.25)");
	static InputAction RTrigger = ButtonSources.AddAction("RTrigger", InputActionType.Button, "<XRController>{RightHand}/{Trigger}", "press(pressPoint=0.25)");

	static InputAction LTriggerButton = ButtonSources.AddAction("LTriggerClick", InputActionType.Button, "<XRController>{LeftHand}/{TriggerButton}");
	static InputAction RTriggerButton = ButtonSources.AddAction("RTriggerClick", InputActionType.Button, "<XRController>{RightHand}/{TriggerButton}");

	static InputAction LBumper = ButtonSources.AddAction("LBumper", InputActionType.Button, "<XRController>{LeftHand}/{ShoulderButton}");
	static InputAction RBumper = ButtonSources.AddAction("RBumper", InputActionType.Button, "<XRController>{RightHand}/{ShoulderButton}");

	static InputAction LStick = ButtonSources.AddAction("LStick", InputActionType.Button, "<XRController>{LeftHand}/{Primary2DAxisClick}");
	static InputAction RStick = ButtonSources.AddAction("RStick", InputActionType.Button, "<XRController>{RightHand}/{Primary2DAxisClick}");

	static InputAction LTrackpad = ButtonSources.AddAction("LTrackpad", InputActionType.Button, "<XRController>{LeftHand}/{Secondary2DAxisForce}", "press(pressPoint=0.25)");
	static InputAction RTrackpad = ButtonSources.AddAction("RTrackpad", InputActionType.Button, "<XRController>{RightHand}/{Secondary2DAxisForce}", "press(pressPoint=0.25)");



	internal static List<BrokeredInput> InputList = new();

	internal static void Initialize()
	{


		foreach(InputAction action in ButtonSources.actions)
		{
			try
			{
				InputList.Add(new BrokeredInput(action));
			}
			catch (Exception ex)
			{
				Debug.Log($"Error creating brokered input for action {action.name}: \n{ex.Message}", false, 2);
			}
		} 

		Core.LoaderLoad += () => ButtonSources.Enable();//Loader disables actionmap when it loads.

	}


}