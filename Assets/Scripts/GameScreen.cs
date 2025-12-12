using UnityEngine;

public class GameScreen : BaseScreen
{
	[SerializeField] BaseScreen levelEndScreen;
	[SerializeField] BaseScreen levelSelectMenu;

	public void EndLevel()
	{
		SetOpen(false);
		levelEndScreen.SetOpen(true);
	}
	public void GoBack()
	{
		SetOpen(false);
		levelSelectMenu.SetOpen(true);
	}

	public void OpenLevel(int levelId)
	{
		SetOpen(true);
		// TODO: set level data
	}
}
