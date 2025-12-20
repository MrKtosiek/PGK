using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName="New Level Definition", menuName = "Level Definition")]
public class LevelDefinition : ScriptableObject
{
    public string levelName;
    public Texture2D inputTexture;

    [Header("Available Filters")]
    public List<FilterData> availableFilters;

    [Header("Correct Solution")]
    [SerializeField] private List<FilterInstance> requiredFilters;
    public IReadOnlyList<FilterInstance> RequiredFilters => requiredFilters;
    //public List<FilterInstance> requiredFilters;
}
