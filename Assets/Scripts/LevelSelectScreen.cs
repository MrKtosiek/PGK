using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelSelectScreen : BaseScreen
{
	[SerializeField] GameScreen gameScreen;
	[SerializeField] BaseScreen mainMenu;

	[SerializeField] Button levelButtonPrefab;
	[SerializeField] Transform levelButtonContainer;

	[SerializeField] LevelManager levelManager;

	protected override void Start()
	{
		base.Start();

		SetupLevelButtons();
	}

	private void SetupLevelButtons()
	{
		for (int i = 0; i < levelManager.Levels.Length; i++)
		{
			LevelDefinition level = levelManager.Levels[i];
			Button button = Instantiate(levelButtonPrefab, levelButtonContainer);

			int levelId = i; // without this all buttons try to open level with id 5
			button.onClick.AddListener(delegate { OpenLevel(levelId); });

			TextMeshProUGUI buttonText = button.GetComponentInChildren<TextMeshProUGUI>();
			buttonText.text = level.levelName;
		}
	}

	public void OpenLevel(int levelId)
	{
		SetOpen(false);
		gameScreen.OpenLevel(levelId);
    }

	public void GoBack()
	{
		SetOpen(false);
		mainMenu.SetOpen(true);
	}
}
