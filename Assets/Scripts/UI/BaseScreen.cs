using UnityEngine;

public class BaseScreen : MonoBehaviour
{
	[SerializeField] GameObject graphics;
	[SerializeField] bool isOpenOnStart;

	protected virtual void Start()
	{
		SetOpen(isOpenOnStart);
	}

	public virtual void SetOpen(bool isOpen)
	{
		graphics.SetActive(isOpen);
	}
}
