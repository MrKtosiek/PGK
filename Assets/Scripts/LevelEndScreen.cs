using UnityEngine;

public class LevelEndScreen : BaseScreen
{
	[SerializeField] BaseScreen mainMenu;
	[SerializeField] GameScreen gameScreen;

	public void Exit()
	{
		SetOpen(false);
		mainMenu.SetOpen(true);
	}
	public void NextLevel()
	{
		SetOpen(false);
		gameScreen.OpenLevel(0);
	}
}
