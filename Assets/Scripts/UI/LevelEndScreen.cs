using UnityEngine;
using UnityEngine.UI;

public class LevelEndScreen : BaseScreen
{
	[SerializeField] BaseScreen mainMenu;
	[SerializeField] GameScreen gameScreen;

	[SerializeField] Button nextLevelButton;

	[SerializeField] LevelManager levelManager;

	[SerializeField] ParticleSystem[] particles;

	public override void SetOpen(bool isOpen)
	{
		base.SetOpen(isOpen);

		// Hide the next level button for the last level
		nextLevelButton.gameObject.SetActive(levelManager.CurrentLevel < levelManager.Levels.Length - 1);

		if (isOpen)
		{
			foreach (var particle in particles)
			{
				particle.Play();
			}
		}
	}

	public void Exit()
	{
		SetOpen(false);
		mainMenu.SetOpen(true);
	}
	public void NextLevel()
	{
		int nextLevel = levelManager.CurrentLevel + 1;
        SetOpen(false);
		gameScreen.OpenLevel(nextLevel);
	}
}
