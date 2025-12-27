using UnityEngine;

public class MainMenu : BaseScreen
{
	[SerializeField] BaseScreen levelSelectMenu;

	public void OpenLevelSelect()
	{
		SetOpen(false);
		levelSelectMenu.SetOpen(true);
	}

	public void Quit()
	{
		Application.Quit();
	}
}
