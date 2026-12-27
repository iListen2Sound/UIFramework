using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.InputSystem.Utilities;
using Il2CppPlayFab.MultiplayerModels;

namespace UIFramework.InputManager;

/// <summary>
/// UI Framework's wrapper for Unity's InputAction
/// </summary>
public class InputWrapper
{
	public InputAction UnityAction { get; private set; }
	//internal BinaryInputs InputSurface { get; private set; }

	public InputWrapper(InputAction action)
	{
		this.UnityAction = action;
		//this.InputSurface = inputSurface;

		Core.Updated += Update;
		UnityAction.Enable();
	}

	public bool WasPressedThisFrame() => UnityAction.WasPressedThisFrame();
	public bool WasReleasedThisFrame() => UnityAction.WasReleasedThisFrame();

	public string name => UnityAction.name;
	public bool enabled => UnityAction.enabled;
	public bool IsPressed() => UnityAction.IsPressed();
	public T ReadValue<T>() where T : struct => UnityAction.ReadValue<T>();


	private Action[] pressedHandlers = Array.Empty<Action>();
	private Action _pressed;

	private Action[] releasedHandlers = Array.Empty<Action>();
	private Action _released;
	/// <summary>
	/// 
	/// </summary>
	public event Action Pressed
	{
		add
		{
			_pressed += value;
			pressedHandlers = _pressed?
				.GetInvocationList()
				.Cast<Action>()
				.ToArray() ?? Array.Empty<Action>();
		}
		remove
		{
			_pressed -= value;
			pressedHandlers = _pressed?
				.GetInvocationList()
				.Cast<Action>()
				.ToArray() ?? Array.Empty<Action>();

		}
	}
	/// <summary>
	/// 
	/// </summary>
	public event Action Released
	{
		add
		{
			_released += value;
			releasedHandlers = _released?
				.GetInvocationList()
				.Cast<Action>()
				.ToArray() ?? Array.Empty<Action>();
		}
		remove
		{
			_released -= value;
			releasedHandlers = _released?
				.GetInvocationList()
				.Cast<Action>()
				.ToArray() ?? Array.Empty<Action>();
		}
	}
	/// <summary>
	/// 
	/// </summary>
	private void Update()
	{
		if(!UnityAction.enabled)
		{

			return;
		}

		if (UnityAction.WasPressedThisFrame())
		{
			
			foreach (var handler in pressedHandlers)
			{
				try
				{
					handler?.Invoke();
				}
				catch (Exception ex)
				{
					Debug.Error($"Error invoking pressed handler for UnityAction {UnityAction.name}: {ex}");
				}
			}
		}

		if (UnityAction.WasReleasedThisFrame())
		{
			foreach (var handler in releasedHandlers)
			{
				try
				{
					handler?.Invoke();
				}
				catch (Exception ex)
				{
					Debug.Error($"Error invoking released handler for UnityAction {UnityAction.name}: {ex}");
				}
			}
		}
	}

}
