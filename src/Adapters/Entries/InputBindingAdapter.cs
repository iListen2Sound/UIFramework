using Il2CppInterop.Runtime;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;
using UIFramework.Adapters;
using UIFramework.InputManager;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using Image = UnityEngine.UI.Image;
using Button = UnityEngine.UI.Button;
using UnityEngine.Android;
using Il2CppPlayFab.EconomyModels;

namespace UIFramework.Adapters;

[RegisterTypeInIl2Cpp]
internal class InputBindingAdapter : DataEntryAdapter
{
	InputFlags selectedInput = InputFlags.None;

	GameObject comboArray => this.gameObject.transform.Find("Data/ComboArray").gameObject;
	GameObject sourceLeft => this.gameObject.transform.Find("SourceSelection/LUsageArray").gameObject;
	GameObject sourceRight => this.gameObject.transform.Find("SourceSelection/RUsageArray").gameObject;

	Toggle chkSequence => this.gameObject.transform.Find("SourceSelection/Options/Sequence").gameObject.GetComponent<Toggle>();
	Button btnReset => this.gameObject.transform.Find("SourceSelection/Options/Reset").gameObject.GetComponent<Button>();
	Toggle chkFilter => this.gameObject.transform.Find("SourceSelection/Options/Reset").gameObject.GetComponent<Toggle>();


	Dictionary<InputFlags, Button> sourceButtons = new();
	Dictionary<InputFlags, GameObject> selectedButtons = new();

	internal void OnValueChanged(object boxedValue)
	{

	}

	protected override void DisplayData(object boxedValue)
	{
		ClearAllSelected();
		PopulateSources();

		btnReset.onClick.AddListener((Action)ClearAllSelected);
	}

	private void ClearAllSelected()
	{
		selectedInput = InputFlags.None;
		for (int i = comboArray.transform.childCount - 1; i >= 0; i--)
		{
			GameObject.Destroy(comboArray.transform.GetChild(i).gameObject);
		}
	}

	private void PopulateSources()
	{
		foreach (string name in Enum.GetNames<InputFlags>())
		{
			if (name == "None")
				continue;

			InputFlags current = Enum.Parse<InputFlags>(name);
			try
			{
				GameObject inputItem = GameObject.Instantiate(Prefabs.ComboItemPrefab, name.Substring(0, 1) == "L" ? sourceLeft.transform : sourceRight.transform);
				inputItem.name = name;
				Image icon = inputItem.transform.GetChild(0).GetComponent<Image>();
				icon.sprite = Prefabs.IconSource[current];

				/*System.Action clickAction = () => { AddSelection(current, inputButton); inputButton.interactable = chkSequence.isOn ? true : false; };*/

				Button inputButton = inputItem.GetComponent<Button>();
				inputButton.onClick.AddListener((Action)(() => { AddSelection(current, inputButton); inputButton.interactable = chkSequence.isOn ? true : false; }));

				//sourceButtons[current] = inputButton; 
			}
			catch (Exception ex)
			{
				Debug.Log($"Error loading icon for button: {name} {ex})");

			}
		}
	}

	private void AddSelection(InputFlags input, Button originator)
	{
		string name = input.ToString();

		GameObject clickedInput = GameObject.Instantiate(Prefabs.ComboItemPrefab, comboArray.transform);
		Image icon = clickedInput.transform.GetChild(0).GetComponent<Image>();
		icon.sprite = Prefabs.IconSource[input];

		Button clickedButton = clickedInput.GetComponent<Button>();
		clickedButton.onClick.AddListener((Action)(() =>
			{
				originator.interactable = true;
				GameObject.Destroy(clickedInput);
				selectedInput &= ~input;
				Debug.Log($"{selectedInput}");
			}
		));

		selectedInput |= input;
		//UpdateDisplay();
		Debug.Log($"{selectedInput}");
	}



	private void RemoveSelection(InputFlags input, GameObject originator)
	{


	}

	private void UpdateDisplay()
	{
		for (int i = comboArray.transform.childCount - 1; i >= 0; i--)
		{
			GameObject.Destroy(comboArray.transform.GetChild(i).gameObject);
		}
		ulong remaining = (ulong)selectedInput;
		while (remaining != 0)
		{
			int bitPosition = BitOperations.TrailingZeroCount(remaining);
			InputFlags flag = (InputFlags)(1 << bitPosition);

			GameObject clickedInput = GameObject.Instantiate(Prefabs.ComboItemPrefab, comboArray.transform);
			Image icon = clickedInput.transform.GetChild(0).GetComponent<Image>();
			icon.sprite = Prefabs.IconSource[flag];



			remaining &= remaining - 1;

		}
	}
}
