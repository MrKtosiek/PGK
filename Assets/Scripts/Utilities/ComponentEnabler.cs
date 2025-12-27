using UnityEngine;
using System.Collections.Generic;

// Potrzebne do komponentów typu ScrollRect, LayoutGroup czy ContentSizeFitter,
// które same zmieniaj¹ wartoœci w edytorze i powoduj¹ ¿e prefaby maj¹ zawsze override'owane wartoœci,
// co bêdzie utrudnia³o mergowanie
public class ComponentEnabler : MonoBehaviour
{
	[SerializeField] List<Behaviour> components = new List<Behaviour>();
	private void Awake()
	{
		foreach (var component in components)
		{
			component.enabled = true;
		}
	}
}
