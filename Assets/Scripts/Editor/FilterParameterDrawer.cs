using UnityEngine;
using UnityEditor;

[CustomPropertyDrawer(typeof(FilterParameter))]
public class FilterParameterDrawer : PropertyDrawer
{
	public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
	{
		EditorGUI.BeginProperty(position, label, property);

		// Get properties
		SerializedProperty id = property.FindPropertyRelative("id");
		SerializedProperty displayName = property.FindPropertyRelative("displayName");
		SerializedProperty type = property.FindPropertyRelative("type");

		SerializedProperty defaultNumberValue = property.FindPropertyRelative("defaultNumberValue");
		SerializedProperty defaultBoolValue = property.FindPropertyRelative("defaultBoolValue");
		SerializedProperty defaultMatrixValue = property.FindPropertyRelative("defaultMatrixValue");
		SerializedProperty defaultBoolMatrixValue = property.FindPropertyRelative("defaultBoolMatrixValue");

		SerializedProperty minNumberValue = property.FindPropertyRelative("minNumberValue");
		SerializedProperty maxNumberValue = property.FindPropertyRelative("maxNumberValue");
		SerializedProperty numberPrecision = property.FindPropertyRelative("numberPrecision");
		SerializedProperty displayPrecision = property.FindPropertyRelative("displayPrecision");

		SerializedProperty minMatrixValue = property.FindPropertyRelative("minMatrixValue");
		SerializedProperty maxMatrixValue = property.FindPropertyRelative("maxMatrixValue");


		// Calculate placements
		float lineHeight = EditorGUIUtility.singleLineHeight;
		float verticalGap = EditorGUIUtility.standardVerticalSpacing;
		float lineOffset = lineHeight + verticalGap;

		var displayNameRect = new Rect(position.x, position.y, 150, lineHeight);
		var typeRect = new Rect(position.x + 155, position.y, position.width - 155, lineHeight);
		var idRect = new Rect(position.x, position.y + lineOffset, position.width, lineHeight);
		var defaultValueRect = new Rect(position.x, position.y + lineOffset * 2, position.width, lineHeight);

		// Draw common fields
		EditorGUI.PropertyField(displayNameRect, displayName, GUIContent.none);
		EditorGUI.PropertyField(typeRect, type, GUIContent.none);
		EditorGUI.PropertyField(idRect, id, new GUIContent(id.displayName));
		
		var foldoutRect = new Rect(position.x, position.y, position.width, lineHeight);
		property.isExpanded = EditorGUI.Foldout(foldoutRect, property.isExpanded, GUIContent.none);

		position.y += lineOffset;

		int indent = EditorGUI.indentLevel;
		EditorGUI.indentLevel++;

		if (property.isExpanded)
		{
			// Draw fields used by specific parameter types
			ParameterType typeEnum = (ParameterType)type.enumValueIndex;
			if (typeEnum == ParameterType.Number)
			{
				var minNumberValueRect = new Rect(position.x, position.y + lineOffset * 2, position.width, lineHeight);
				var maxNumberValueRect = new Rect(position.x, position.y + lineOffset * 3, position.width, lineHeight);

				var numberPrecisionRect = new Rect(position.x, position.y + lineOffset * 4, position.width, lineHeight);
				var displayPrecisionRect = new Rect(position.x, position.y + lineOffset * 5, position.width, lineHeight);

				EditorGUI.PropertyField(defaultValueRect, defaultNumberValue, new GUIContent(defaultNumberValue.displayName));

				EditorGUI.PropertyField(minNumberValueRect, minNumberValue, new GUIContent(minNumberValue.displayName));
				EditorGUI.PropertyField(maxNumberValueRect, maxNumberValue, new GUIContent(maxNumberValue.displayName));

				EditorGUI.PropertyField(numberPrecisionRect, numberPrecision, new GUIContent(numberPrecision.displayName));
				EditorGUI.PropertyField(displayPrecisionRect, displayPrecision, new GUIContent(displayPrecision.displayName));
			}
			else if (typeEnum == ParameterType.Bool)
			{
				EditorGUI.PropertyField(defaultValueRect, defaultBoolValue, new GUIContent(defaultBoolValue.displayName));
			}
			else if (typeEnum == ParameterType.Matrix)
			{
				float minValuePos = position.y + lineOffset * 2;
				if (defaultMatrixValue.isExpanded)
				{
					minValuePos += lineHeight * 2.8f;
					minValuePos += lineHeight * defaultMatrixValue.arraySize;
				}

				var minMatrixValueRect = new Rect(position.x, minValuePos, position.width, lineHeight);
				var maxMatrixValueRect = new Rect(position.x, minValuePos + lineOffset, position.width, lineHeight);

				EditorGUI.PropertyField(defaultValueRect, defaultMatrixValue, new GUIContent(defaultMatrixValue.displayName));

				EditorGUI.PropertyField(minMatrixValueRect, minMatrixValue, new GUIContent(minMatrixValue.displayName));
				EditorGUI.PropertyField(maxMatrixValueRect, maxMatrixValue, new GUIContent(maxMatrixValue.displayName));
			}
			else if (typeEnum == ParameterType.BoolMatrix)
			{
				EditorGUI.PropertyField(defaultValueRect, defaultBoolMatrixValue, new GUIContent(defaultBoolMatrixValue.displayName));
			}
		}

		EditorGUI.indentLevel = indent;

		EditorGUI.EndProperty();
	}

	public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
	{
		if (!property.isExpanded)
		{
			return EditorGUIUtility.singleLineHeight;
		}

		ParameterType type = (ParameterType)property.FindPropertyRelative("type").enumValueIndex;
		if (type == ParameterType.Number)
		{
			return EditorGUIUtility.singleLineHeight * 7.6f;
		}
		else if (type == ParameterType.Bool)
		{
			return EditorGUIUtility.singleLineHeight * 3.2f;
		}
		else if (type == ParameterType.Matrix)
		{
			SerializedProperty defaultMatrixValue = property.FindPropertyRelative("defaultMatrixValue");
			float height = 5.5f;
			if (defaultMatrixValue.isExpanded)
			{
				height += 3;
				height += defaultMatrixValue.arraySize;
			}
			return EditorGUIUtility.singleLineHeight * height;
		}
		else if (type == ParameterType.BoolMatrix)
		{
			SerializedProperty defaultBoolMatrixValue = property.FindPropertyRelative("defaultBoolMatrixValue");
			float height = 3.4f;
			if (defaultBoolMatrixValue.isExpanded)
			{
				height += 2.5f;
				height += defaultBoolMatrixValue.arraySize;
			}
			return EditorGUIUtility.singleLineHeight * height;
		}
		return EditorGUIUtility.singleLineHeight * 3;
	}
}
