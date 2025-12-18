using TMPro;
using UnityEngine;

public class GameScreen : BaseScreen
{
	[SerializeField] BaseScreen levelEndScreen;
	[SerializeField] BaseScreen levelSelectMenu;
    [SerializeField] TextMeshProUGUI levelTitleText;
    public int CurrentLevel { get; private set; }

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
        CurrentLevel = levelId;
        SetOpen(true);
        UpdateTitle();
        Debug.Log("Level: " + levelId);
        // TODO: set level data
    }

	private void UpdateTitle()
	{
		levelTitleText.text = $"Level {CurrentLevel + 1}";
    }
}
