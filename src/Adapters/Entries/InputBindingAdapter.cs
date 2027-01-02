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
using Il2CppTMPro;

namespace UIFramework.Adapters;

[RegisterTypeInIl2Cpp]
internal class InputBindingAdapter : DataEntryAdapter
{
	InputFlags loadedValue;
	InputFlags selectedInput = InputFlags.None;

	GameObject comboArray => this.gameObject.transform.Find("Data/ComboArray").gameObject;
	GameObject sourceLeft => this.gameObject.transform.Find("SourceSelection/LUsageArray").gameObject;
	GameObject sourceRight => this.gameObject.transform.Find("SourceSelection/RUsageArray").gameObject;

	Toggle chkSequence => this.gameObject.transform.Find("SourceSelection/Options/Sequence").GetComponent<Toggle>();
	Button btnReset => this.gameObject.transform.Find("SourceSelection/Options/Reset").GetComponent<Button>();
	Toggle chkFilter => this.gameObject.transform.Find("SourceSelection/Options/Reset").GetComponent<Toggle>();

	GameObject pnlSources => this.gameObject.transform.Find("SourceSelection").gameObject;
	Button btnEdit => this.transform.Find("EditOptions/Edit").GetComponent<Button>();




	Dictionary<InputFlags, Button> sourceButtons = new();
	Dictionary<InputFlags, GameObject> selectedButtons = new();

	internal void OnValueChanged(object boxedValue)
	{

	}

	protected override void DisplayData(object boxedValue)
	{
		ClearAllSelected();
		PopulateSources();

		btnReset.onClick.AddListener((Action)(() => UI.RequestRefresh(EntryModel.ParentCategory.ParentMod)));
		btnEdit.onClick.AddListener((Action)ToggleEdit);
		pnlSources.SetActive(false);

		loadedValue = (InputFlags)boxedValue;

		ulong inputsToDisplay = (ulong)loadedValue;
		while (inputsToDisplay > 0)
		{
			ulong lowestBit = inputsToDisplay & (~inputsToDisplay + 1);
			InputFlags currentExtractedFlag = (InputFlags)lowestBit;
			AddSelection(currentExtractedFlag, sourceButtons[currentExtractedFlag]);
			sourceButtons[currentExtractedFlag].interactable = false;

			inputsToDisplay &= inputsToDisplay - 1;

		}

	}


	private void ToggleEdit()
	{
		pnlSources.SetActive(!pnlSources.activeSelf);
		btnEdit.gameObject.GetComponentInChildren<TextMeshProUGUI>().text = pnlSources.activeSelf ? "Done" : "Edit";

	}

	private void ClearAllSelected()
	{
		selectedInput = InputFlags.None;
		for (int i = comboArray.transform.childCount - 1; i >= 0; i--)
		{
			GameObject.Destroy(comboArray.transform.GetChild(i).gameObject);
		}

		foreach (KeyValuePair<InputFlags, Button> entry in sourceButtons)
		{
			entry.Value.interactable = true;
		}


		Debug.Log($"{selectedInput}");
	}

	private void PopulateSources()
	{

		
		InputFlags exclusions;
		
		//Add more exclusions as needed (left hand only)
		exclusions = Broker.ExclusionsDefault;

		//Bitshift and union currently defined exclusions to get right hand
		exclusions |= Broker.ExclusionsSteamFrame;

		exclusions |= (InputFlags)((ulong)exclusions << 1);
		foreach (InputFlags current in Enum.GetValues<InputFlags>())
		{
			if (current == InputFlags.None)
				continue;

			

			try
			{
				
				GameObject inputItem = GameObject.Instantiate(Prefabs.ComboItemPrefab, (BitOperations.TrailingZeroCount((ulong)current) % 2 == 0) ? sourceLeft.transform : sourceRight.transform);
				inputItem.name = current.ToString();
				Image icon = inputItem.transform.GetChild(0).GetComponent<Image>();
				icon.sprite = Prefabs.IconSource[current];

				/*System.Action clickAction = () => { AddSelection(current, inputButton); inputButton.interactable = chkSequence.isOn ? true : false; };*/

				Button inputButton = inputItem.GetComponent<Button>();
				inputButton.onClick.AddListener((Action)(() => { AddSelection(current, inputButton); inputButton.interactable = chkSequence.isOn ? true : false; }));

				sourceButtons[current] = inputButton;

				//Disable items that have positive exclusion flags
				inputItem.SetActive((exclusions & current) == 0);
				Debug.Log($"{current} Excluded: {(exclusions & current) != 0} ");

			}
			catch (Exception ex)
			{
				Debug.Log($"Error loading icon for button: {current} {ex})");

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
		clickedButton.onClick.AddListener((Action)
		(() =>
			{
				if (!pnlSources.activeSelf)
					return;
				originator.interactable = true;
				GameObject.Destroy(clickedInput);
				selectedInput &= ~input;
				Debug.Log($"{selectedInput}");
			}
		));

		selectedInput |= input;
		//UpdateDisplay();
		Debug.Log($"{selectedInput}");

		//SubmitValue(selectedInput);
	}

	public override void PreSaveAction()
	{
		Debug.Log($"Inputs: PresaveAction called");
		SubmitValue(selectedInput);
	}


}
