using System.Linq;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
	[SerializeField] GameInterface gameInterface;
	[field: SerializeField] public LevelDefinition[] Levels { get; private set; }
	public int CurrentLevel { get; private set; }

	private void Start()
	{
		CheckForImpossibleLevels();
	}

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
		gameInterface.SetTextures(level.inputTexture, level.requiredFilters, level.imageType);
	}

	private void CheckForImpossibleLevels()
	{
		foreach (var level in Levels)
		{
			if (level.requiredFilters.Any(rf => !level.availableFilters.Contains(rf.id)))
			{
				Debug.LogWarning($"Some required filters are not available in: {level.name}");
			}
		}
	}
}
