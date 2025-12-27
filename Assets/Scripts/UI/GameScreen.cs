using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameScreen : BaseScreen
{
	[SerializeField] BaseScreen levelEndScreen;
	[SerializeField] BaseScreen levelSelectMenu;
	[SerializeField] TextMeshProUGUI levelTitleText;

	[SerializeField] LevelManager levelManager;
	[SerializeField] GameInterface gameInterface;

	[SerializeField] PopupEffect incorrectPopup;

	protected override void Start()
	{
		// this is used instead of Start() in GameInterface to fix a race condition
		// without this the child GameInterface could be disabled before it could run its Start and set up stuff
		gameInterface.Initialize();

		base.Start();
	}

	public void EndLevel()
	{
		// maybe make this run only after the filters have been applied, to hide the fact that only parameters are being checked

		LevelDefinition currentLevel = levelManager.Levels[levelManager.CurrentLevel];
		List<FilterInstance> appliedFilters = gameInterface.GetAppliedFilters();
		bool solutionCorrect = LevelValidator.ValidateLevelSolution(currentLevel, appliedFilters);

		if (solutionCorrect)
		{
			SetOpen(false);
			levelEndScreen.SetOpen(true);
			gameInterface.ClearLevel();
		}
		else
		{
			incorrectPopup.Activate();
		}
	}
	public void GoBack()
	{
		SetOpen(false);
		levelSelectMenu.SetOpen(true);
		gameInterface.ClearLevel();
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
