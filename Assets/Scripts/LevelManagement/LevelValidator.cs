using System;
using System.Collections.Generic;
using System.Linq;

public class LevelValidator
{
	public static bool ValidateLevelSolution(LevelDefinition level, List<FilterInstance> appliedFilters)
	{
		// TODO: ignore filters with no effect?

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

	public static List<SolutionFilterState> GetSolutionHints(LevelDefinition level, List<FilterInstance> appliedFilters)
	{
		List<SolutionFilterState> solutionFilterStates = Enumerable
			.Repeat(SolutionFilterState.None, appliedFilters.Count)
			.ToList();

		var required = level.requiredFilters;
		var usedRequiredIndices = new HashSet<int>();

		for (int appliedIndex = 0; appliedIndex < appliedFilters.Count; appliedIndex++)
		{
			var applied = appliedFilters[appliedIndex];

			// find the next unused required filter with the same id
			int requiredIndex = -1;
			for (int i = 0; i < required.Count; i++)
			{
				if (usedRequiredIndices.Contains(i))
					continue;

				if (required[i].id == applied.id)
				{
					requiredIndex = i;
					break;
				}
			}

			// 1. unnecessary filter
			if (requiredIndex == -1)
			{
				solutionFilterStates[appliedIndex] = SolutionFilterState.Unnecessary;
				continue;
			}

			usedRequiredIndices.Add(requiredIndex);

			// 2. wrong order
			if (requiredIndex != appliedIndex)
			{
				solutionFilterStates[appliedIndex] = SolutionFilterState.WrongOrder;
				continue;
			}

			// 3. wrong parameters
			if (!required[requiredIndex].IsEqual(applied))
			{
				solutionFilterStates[appliedIndex] = SolutionFilterState.WrongParams;
				continue;
			}

			solutionFilterStates[appliedIndex] = SolutionFilterState.Correct;
		}

		return solutionFilterStates;
	}
}
