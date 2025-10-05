using UnityEngine;
using UnityEditor;

[CustomPropertyDrawer(typeof(TagSelectorAttribute))]
public class TagSelectorDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (property.propertyType == SerializedPropertyType.String)
        {
            EditorGUI.BeginProperty(position, label, property);

            var attrib = attribute as TagSelectorAttribute;
            string[] tags = UnityEditorInternal.InternalEditorUtility.tags;
            int selectedIndex = Mathf.Max(0, System.Array.IndexOf(tags, property.stringValue));
            selectedIndex = EditorGUI.Popup(position, label.text, selectedIndex, tags);
            property.stringValue = tags[selectedIndex];

            EditorGUI.EndProperty();
        }
        else
        {
            EditorGUI.PropertyField(position, property, label);
        }
    }
}

public class TagSelectorAttribute : PropertyAttribute { }