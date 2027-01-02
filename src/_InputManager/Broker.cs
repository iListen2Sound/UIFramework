using MelonLoader;
using System.Collections;
using System.Reflection;
using System.ComponentModel.DataAnnotations;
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


	//define exclusions and uniques for each controller type. Only define the left value then bitshift to get the right value.

	public const InputFlags UniquesSteamFrame = InputFlags.LTop | InputFlags.LOutside | InputFlags.LBumper;
	public const InputFlags UniquesIndex = InputFlags.LTrackpad | InputFlags.LGripForce;



	public const InputFlags ExclusionsDefault = InputFlags.LSystem | InputFlags.LGripClick | InputFlags.LTriggerClick;

	public const InputFlags ExclusionsSteamFrame = InputFlags.LGripForce | InputFlags.LTrackpad | UniquesIndex;

	public const InputFlags ExclusionsQuest = InputFlags.LMenu | UniquesIndex | UniquesSteamFrame;


	private static InputFlags ActiveInputs = InputFlags.None;

	internal static Dictionary<InputFlags, BrokeredInput> InputDict = new();
	internal static void Initialize()
	{

		Core.LoaderLoad += InitialLodaer; //=> ButtonSources.Enable();//Loader disables actionmap when it loads.
		
	}

	static void InitialLodaer()
	{
		

		if (Core.args.Contains("-debugKeyBinds"))
			Debug.Log($"-debugKeyBinds enabled. Adding keyboard bindings to inputs");


		foreach (InputFlags input in Enum.GetValues(typeof(InputFlags)))
		{
			if (input == InputFlags.None) continue;
			ButtonSources.Disable();
			Type inputFlagType = input.GetType();
			try
			{
				DisplayAttribute attr = inputFlagType.GetField(input.ToString()).GetCustomAttribute<DisplayAttribute>();

				Debug.Log(String.Join("| ", attr.ShortName, InputActionType.Button, attr.Name, attr.Prompt == "analog" ? pressPoint : null));
				BrokeredInput brokered = new
				(
					ButtonSources.AddAction(attr.ShortName, InputActionType.Button, attr.Name, attr.Prompt == "analog" ? pressPoint : null)
				);
				if (Core.args.Contains("-debugKeyBinds"))
				{
					Debug.Log($"-debugKeyBinds enabled. Adding keyboard bindings to inputs");
					brokered.UnityAction.AddBinding(attr.Description);
				}

				InputDict[input] = brokered;

			}
			catch (Exception ex)
			{
				Debug.Log($"Error creating brokered input for input {input}: \n{ex}", false, 2);
			}
		}
		ButtonSources.Enable();
		Core.Updated += OnUpdate;
	}

	static void OnUpdate()
	{
		foreach (InputFlags current in InputDict.Keys)
		{
			if (InputDict[current].UnityAction.WasPressedThisFrame())
			{
				ActiveInputs |= current;
			}
			if (InputDict[current].UnityAction.WasReleasedThisFrame())
			{
				ActiveInputs &= ~current;
			}
		}

		Debug.DiffLog($"{ActiveInputs}");
	}


}