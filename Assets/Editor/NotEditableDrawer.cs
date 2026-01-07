#if UNITY_EDITOR

using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(NotEditableAttribute))]
public class NotEditableDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        GUI.enabled = false;                        // Disable editing
        EditorGUI.PropertyField(position, property, label, true);
        GUI.enabled = true;                         // Restore state
    }
}
#endif