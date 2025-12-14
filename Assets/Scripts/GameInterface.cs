using UnityEngine;

public class GameInterface : MonoBehaviour
{
	[SerializeField] Transform filterContainer;
	[SerializeField] FilterDisplay filterDisplayPrefab;
	[SerializeField] GameObject filterSelectionModal;

	private void Start()
	{
		filterSelectionModal.SetActive(false);
	}

	public void OpenFilterSelection()
	{
		filterSelectionModal.SetActive(true);
	}

	public void CloseFilterSelection()
	{
		filterSelectionModal.SetActive(false);
	}

	public void SelectFilter(int filterId) // int a nie FilterId ¿eby da³o siê dodaæ do callbacka z przycisku
	{
		CloseFilterSelection();
		FilterDisplay filterDisplay = Instantiate(filterDisplayPrefab, filterContainer);
		filterDisplay.SetFilter((FilterId)filterId);
		filterDisplay.onMoveUp += delegate { MoveFilterUp(filterDisplay); };
		filterDisplay.onMoveDown += delegate { MoveFilterDown(filterDisplay); };
		filterDisplay.onDelete += delegate { DeleteFilter(filterDisplay); };
		OnButtonOrderChanged();
	}

	private void MoveFilterUp(FilterDisplay filter)
	{
		filter.transform.SetSiblingIndex(filter.transform.GetSiblingIndex() - 1);
		OnButtonOrderChanged();
	}
	private void MoveFilterDown(FilterDisplay filter)
	{
		filter.transform.SetSiblingIndex(filter.transform.GetSiblingIndex() + 1);
		OnButtonOrderChanged();
	}
	private void DeleteFilter(FilterDisplay filter)
	{
		DestroyImmediate(filter.gameObject);
		OnButtonOrderChanged();
	}

	private void OnButtonOrderChanged()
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
