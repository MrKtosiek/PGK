using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameInterface : MonoBehaviour
{
	[SerializeField] Transform filterContainer;
	[SerializeField] FilterDisplay filterDisplayPrefab;
	[SerializeField] GameObject filterSelectionModal;

	[SerializeField] Transform filterButtonContainer;
	[SerializeField] Button filterButtonPrefab;

	[SerializeField] FilterData[] filterData;
	private Dictionary<FilterId, FilterData> filters;

	private void Start()
	{
		filterSelectionModal.SetActive(false);

		SetupFilterDictionary();
		SetupFilterButtons();
	}

	private void SetupFilterDictionary()
	{
		// copy filter data to dictionary for faster access
		filters = new Dictionary<FilterId, FilterData>();
		foreach (var filter in filterData)
		{
			filters.Add(filter.id, filter);
		}
	}

	private void SetupFilterButtons()
	{
		foreach (var filter in filterData)
		{
			Button button = Instantiate(filterButtonPrefab, filterButtonContainer);
			
			button.onClick.AddListener(delegate { SelectFilter(filter.id); });

			TextMeshProUGUI buttonText = button.GetComponentInChildren<TextMeshProUGUI>();
			buttonText.text = filter.displayName;
		}
	}

	public void OpenFilterSelection()
	{
		filterSelectionModal.SetActive(true);
	}
	public void CloseFilterSelection()
	{
		filterSelectionModal.SetActive(false);
	}

	public void SelectFilter(FilterId filterId)
	{
		CloseFilterSelection();
		FilterDisplay filterDisplay = Instantiate(filterDisplayPrefab, filterContainer);

		FilterData filter = filters[filterId];
		filterDisplay.SetFilter(filter);

		filterDisplay.onMoveUp += delegate { MoveFilterUp(filterDisplay); };
		filterDisplay.onMoveDown += delegate { MoveFilterDown(filterDisplay); };
		filterDisplay.onDelete += delegate { DeleteFilter(filterDisplay); };

		OnFilterOrderChanged();
	}

	private void MoveFilterUp(FilterDisplay filter)
	{
		filter.transform.SetSiblingIndex(filter.transform.GetSiblingIndex() - 1);
		OnFilterOrderChanged();
	}
	private void MoveFilterDown(FilterDisplay filter)
	{
		filter.transform.SetSiblingIndex(filter.transform.GetSiblingIndex() + 1);
		OnFilterOrderChanged();
	}
	private void DeleteFilter(FilterDisplay filter)
	{
		DestroyImmediate(filter.gameObject);
		OnFilterOrderChanged();
	}

	private void OnFilterOrderChanged()
	{
		FilterDisplay[] filters = filterContainer.GetComponentsInChildren<FilterDisplay>();
		foreach (FilterDisplay filter in filters)
		{
			filter.UpdateMovementButtons();
		}
	}

	public void OnLevelEnded()
	{
		FilterDisplay[] filters = filterContainer.GetComponentsInChildren<FilterDisplay>();
		foreach (FilterDisplay filter in filters)
		{
			Destroy(filter.gameObject);
		}
	}
}
