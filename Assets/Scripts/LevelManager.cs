using UnityEngine;

public class LevelManager : MonoBehaviour
{
	[SerializeField] GameInterface gameInterface;
	[field: SerializeField] public LevelDefinition[] Levels { get; private set; }
	public int CurrentLevel { get; private set; }

	public void LoadLevel(int levelId)
	{
		if (levelId < 0 || levelId >= Levels.Length)
		{
			Debug.LogWarning($"Invalid level ID: {levelId}");
			return;
		}

		CurrentLevel = levelId;
		
		LevelDefinition level = Levels[levelId];
		gameInterface.SetAvailableFilters(level.availableFilters);
		gameInterface.SetInputTexture(level.inputTexture);
	}
}
