using Mono.Cecil.Cil;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName="New Level Definition", menuName = "Level Definition")]
public class LevelDefinition : ScriptableObject
{
    public string levelName;
    public Texture2D inputTexture;
    public ImageTypeId imageType;  

    [Header("Available Filters")]
    public List<FilterId> availableFilters;

    [Header("Correct Solution")]
    public List<FilterInstance> requiredFilters;
}
