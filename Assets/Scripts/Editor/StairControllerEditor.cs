using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(StairController))]
public class StairControllerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        DrawPropertiesExcluding(serializedObject, "heightStair");
        SerializedProperty height = serializedObject.FindProperty("heightStair");

        EditorGUILayout.LabelField("Height Stair", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();


        if (GUILayout.Button("-1 m", GUILayout.Width(50)))
        {
            Undo.RecordObject(target, "Stair height -1m");
            height.floatValue = Mathf.Max(1f, height.floatValue - 1f);
            serializedObject.ApplyModifiedProperties();
            if (PrefabUtility.IsPartOfPrefabInstance(target))
                PrefabUtility.RecordPrefabInstancePropertyModifications(target);
            ((StairController)target).ChangeHeight();
        }

        EditorGUI.BeginChangeCheck();
        int newHeight = EditorGUILayout.IntField(Mathf.RoundToInt(height.floatValue));
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(target, "Change stair height");
            height.floatValue = Mathf.Max(1f, newHeight);
            serializedObject.ApplyModifiedProperties();
            if (PrefabUtility.IsPartOfPrefabInstance(target))
                PrefabUtility.RecordPrefabInstancePropertyModifications(target);
            ((StairController)target).ChangeHeight();
        }

        if (GUILayout.Button("+1 m", GUILayout.Width(50)))
        {
            Undo.RecordObject(target, "Stair height +1m");
            height.floatValue += 1f;
            serializedObject.ApplyModifiedProperties();

            if (PrefabUtility.IsPartOfPrefabInstance(target))
                PrefabUtility.RecordPrefabInstancePropertyModifications(target);
            ((StairController)target).ChangeHeight();
        }

        serializedObject.ApplyModifiedProperties();
        EditorGUILayout.EndHorizontal();
    }
}

