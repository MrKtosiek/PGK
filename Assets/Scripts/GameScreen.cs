using TMPro;
using UnityEngine;

public class GameScreen : BaseScreen
{
	[SerializeField] BaseScreen levelEndScreen;
	[SerializeField] BaseScreen levelSelectMenu;
	[SerializeField] TextMeshProUGUI levelTitleText;

	[SerializeField] LevelManager levelManager;

	public void EndLevel()
	{
		// TODO: check solution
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
		// TODO: make the level manager open the game screen, not the other way?
		levelManager.LoadLevel(levelId);

		SetOpen(true);
		UpdateTitle();
	}

	private void UpdateTitle()
	{
		levelTitleText.text = levelManager.Levels[levelManager.CurrentLevel].levelName;
	}
}
