using System.ComponentModel.DataAnnotations;
#pragma warning disable 1591

/// <summary>
/// Types of prefab
/// </summary>
public enum PrefabType
{
	[Display(Name = "Default", Description = "Defaults to basic string input")]
	Default,
	[Display(Name = "Text Field", Description = "Basic text field input")]
	TextField,
	[Display(Name = "Toggle", Description = "A simple on/off Toggle")]
	Toggle,
	[Display(Name = "Int input", Description = "An Input for inputing Numeric Integers")]
	NumericInt,
	[Display(Name = "Float input", Description = "An Input for inputing Floating Point Numbers")]
	NumericFloat,
	[Display(Name = "Button", Description = "A simple button that can be clicked to trigger an action")]
	Button,
	[Display(Name = "Dropdown", Description = "A dropdown menu for selecting from multiple options")]
	Dropdown,
	[Display(Name = "Slider", Description = "A slider for selecting a value within a range")]
	Slider,
	[Display(Name = "InputBinding", Description = "A selection menu for VR controller inputs")]
	InputBinding,
	/*
	MultiCheckbox,
	RadioButton*/

}