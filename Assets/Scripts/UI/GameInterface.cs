using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.VersionControl.Asset;

public class GameInterface : MonoBehaviour
{
	[SerializeField] Transform filterContainer;
	[SerializeField] FilterDisplay filterDisplayPrefab;
	[SerializeField] GameObject filterSelectionModal;

	private Texture2D originalTexture;
	[SerializeField] RawImage sourceImage;
	[SerializeField] RawImage targetImage;
	[SerializeField] ImageTypeId imageType;

    [SerializeField] Transform filterButtonContainer;
	[SerializeField] Button filterButtonPrefab;

	[SerializeField] FilterData[] filterData;
	private Dictionary<FilterId, FilterData> filters;

	private Dictionary<FilterId, Button> filterButtons;

	[HideInInspector] public bool filtersEnabled = true;

	public void Initialize()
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
		filterButtons = new Dictionary<FilterId, Button>();
		foreach (FilterData filter in filterData)
		{
			Button button = Instantiate(filterButtonPrefab, filterButtonContainer);
			
			button.onClick.AddListener(delegate { SelectFilter(filter.id); });

			TextMeshProUGUI buttonText = button.GetComponentInChildren<TextMeshProUGUI>();
			buttonText.text = filter.displayName;

			filterButtons.Add(filter.id, button);
		}
	}

	public void SetAvailableFilters(List<FilterId> availableFilters)
	{
		foreach (Button button in filterButtons.Values)
		{
			button.gameObject.SetActive(false);
		}

		foreach(FilterId filter in availableFilters)
		{
			filterButtons[filter].gameObject.SetActive(true);
		}
	}
	public void SetTextures(Texture2D texture, List<FilterInstance> filters, ImageTypeId imageType)
	{
		originalTexture = texture;
		sourceImage.texture = texture;
        this.imageType = imageType;
        targetImage.texture = FilterProcessor.ApplyPipeline(texture, filters, imageType);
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
		filterDisplay.onChange += delegate { OnFiltersChanged(); };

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

		OnFiltersChanged();
	}
	private void OnFiltersChanged()
	{
		if (filtersEnabled)
		{
			sourceImage.texture = FilterProcessor.ApplyPipeline(originalTexture, GetAppliedFilters(), imageType);
		}
		else
		{
			sourceImage.texture = originalTexture;
		}

		ResetFilterStates();
	}

	public void OnFiltersToggled(bool isOn)
	{
		filtersEnabled = isOn;
		OnFiltersChanged();
	}

	public List<FilterInstance> GetAppliedFilters(bool includeDisabled = false)
	{
		List<FilterInstance> appliedFilters = filterContainer.GetComponentsInChildren<FilterDisplay>()
			.Where(filter => filter.filterEnabled || includeDisabled)
			.Select(fd => fd.filter)
			.ToList();
		return appliedFilters;
	}

	private List<FilterDisplay> GetAppliedFilterDisplays(bool includeDisabled = false)
	{
		List<FilterDisplay> appliedFilters = filterContainer.GetComponentsInChildren<FilterDisplay>()
			.Where(filter => filter.filterEnabled || includeDisabled)
			.ToList();
		return appliedFilters;
	}

	public void SetFilterStates(List<SolutionFilterState> states)
	{
		List<FilterDisplay> appliedFilters = GetAppliedFilterDisplays(includeDisabled: false);

		for (int i = 0; i < appliedFilters.Count; i++)
		{
			appliedFilters[i].SetFilterState(states[i]);
		}
	}
	public void ResetFilterStates()
	{
		List<FilterDisplay> appliedFilters = GetAppliedFilterDisplays(includeDisabled: true);
		for (int i = 0; i < appliedFilters.Count; i++)
		{
			appliedFilters[i].SetFilterState(SolutionFilterState.None);
		}
	}

	public void ClearLevel()
	{
		FilterDisplay[] filters = filterContainer.GetComponentsInChildren<FilterDisplay>();
		foreach (FilterDisplay filter in filters)
		{
			Destroy(filter.gameObject);
		}
	}
}
