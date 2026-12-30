using Il2CppInterop.Runtime;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UIFramework.Adapters;
using UIFramework.InputManager;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using Image = UnityEngine.UI.Image;
namespace UIFramework.Adapters;

[RegisterTypeInIl2Cpp]
internal class InputBindingAdapter : DataEntryAdapter
{
	InputFlags selectedInput = InputFlags.None;

	GameObject comboArray => this.gameObject.transform.Find("Data/ComboArray").gameObject;
	GameObject sourceLeft => this.gameObject.transform.Find("SourceSelection/LUsageArray").gameObject;
	GameObject sourceRight => this.gameObject.transform.Find("SourceSelection/RUsageArray").gameObject;

	GameObject chkSequence => this.gameObject.transform.Find("SourceSelection/Options/Sequence").gameObject;
	Button btnReset => this.gameObject.transform.Find("SourceSelection/Options/Reset").gameObject.GetComponent<Button>();
	GameObject chkFilter => this.gameObject.transform.Find("SourceSelection/Options/Reset").gameObject;


	internal void OnValueChanged(object boxedValue)
	{

	}

	protected override void DisplayData(object boxedValue)
	{
		ClearAllSelected();
		PopulateSources();

		btnReset.onClick.AddListener((UnityAction)ClearAllSelected);
	}

	private void ClearAllSelected()
	{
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
				Image icon = inputItem.transform.GetChild(0).GetComponent<Image>();
				icon.sprite = Prefabs.IconSource[current];


			}
			catch (Exception ex)
			{
				Debug.Log($"Error loading icon for button: {name} {ex})");

			}


		}

	}

	

	
}
