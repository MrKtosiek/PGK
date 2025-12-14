using UnityEngine;
using UnityEngine.UI;

public class FilterDisplay : MonoBehaviour
{
	public FilterId filter;

	[SerializeField] Button moveUpButton;
	[SerializeField] Button moveDownButton;

	public delegate void OnMoveUp();
	public event OnMoveUp onMoveUp;
	public delegate void OnMoveDown();
	public event OnMoveDown onMoveDown;
	public delegate void OnDelete();
	public event OnDelete onDelete;

	public void SetFilter(FilterId filterId)
	{
		filter = filterId;

		// TODO: setup filter name & settings ui
	}

	public void UpdateMovementButtons()
	{
		moveUpButton.interactable = transform.GetSiblingIndex() != 0;
		moveDownButton.interactable = transform.GetSiblingIndex() != transform.parent.childCount - 1;
	}

	public void OnMoveUpPressed()
	{
		onMoveUp?.Invoke();
	}
	public void OnMoveDownPressed()
	{
		onMoveDown?.Invoke();
	}
	public void OnDeletePressed()
	{
		onDelete?.Invoke();
	}
}
