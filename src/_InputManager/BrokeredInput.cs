using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UIFramework.InputManager;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.InputSystem.Utilities;
using Il2CppPlayFab.MultiplayerModels;
using Il2CppRUMBLE.MoveSystem;


namespace UIFramework.InputManager;

internal class BrokeredInput : WrappedInput
{
	internal InputFlags Input { get; private set; }
	internal BrokeredInput(InputFlags inputEnum, InputActionType type, string binding=null, string unityInteraction=null ) : base(new InputAction(inputEnum.ToString(), type, binding, unityInteraction))
	{
		Input = inputEnum;
		Pressed += () => Debug.Log($"Brokered Input Pressed: {Input}");
	}

	internal BrokeredInput(InputAction inputAction) : base(inputAction)
	{
		if (Enum.TryParse<InputFlags>(inputAction.name, out InputFlags inputEnum))
		{
			Input = inputEnum;
			Debug.Log($"Successfully added {Input} to brokered input");
		}
		else
		{
			throw new ArgumentException($"InputAction name '{inputAction.name}' does not match any InputFlags enum value.");
		}
		Pressed += () => Debug.Log($"Brokered Input Pressed: {Input}", true);
		Released += () => Debug.Log($"Brokered Input Released: {Input}", true);
	}
}
