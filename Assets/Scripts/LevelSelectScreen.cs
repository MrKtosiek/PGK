using UnityEngine;

public class LevelSelectScreen : BaseScreen
{
	[SerializeField] GameScreen gameScreen;
	[SerializeField] BaseScreen mainMenu;

	public void OpenLevel(int levelId)
	{
		SetOpen(false);
		gameScreen.OpenLevel(levelId);
		Debug.Log("Selected Level: " + levelId);
    }

	public void GoBack()
	{
		SetOpen(false);
		mainMenu.SetOpen(true);
	}
}
