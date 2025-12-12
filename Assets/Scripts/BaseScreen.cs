using UnityEngine;

public class BaseScreen : MonoBehaviour
{
	[SerializeField] GameObject graphics;
	[SerializeField] bool isOpenOnStart;

	private void Start()
	{
		SetOpen(isOpenOnStart);
	}

	public void SetOpen(bool isOpen)
	{
		graphics.SetActive(isOpen);
	}
}
