using System.Collections.Generic;

public class LevelValidator
{
	public static bool ValidateLevelSolution(LevelDefinition level, List<FilterInstance> appliedFilters)
	{
		// TODO: ignore disabled filters / filters with no effect?

		if (level.requiredFilters.Count != appliedFilters.Count)
		{
			return false;
		}

		for (int i = 0; i < level.requiredFilters.Count; i++)
		{
			FilterInstance requiredFilter = level.requiredFilters[i];
			FilterInstance appliedFilter = appliedFilters[i];

			if (!requiredFilter.IsEqual(appliedFilter))
			{
				return false;
			}
		}

		return true;
	}
}
