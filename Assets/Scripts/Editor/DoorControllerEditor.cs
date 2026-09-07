using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

[CustomEditor(typeof(DoorController))]
public class DoorControllerEditor : Editor
{
    public override VisualElement CreateInspectorGUI()
    {
        VisualElement root = new VisualElement();
        InspectorElement.FillDefaultInspector(root, serializedObject, this);
        SerializedProperty sizeProp = serializedObject.FindProperty("sizeInteractZone");
        root.TrackPropertyValue(sizeProp, _ =>
        {
            DoorController door = (DoorController)target;
            Undo.RecordObject(door, "Change interact zone");
            door.SetupInteractZone();
            MarkDirty(door);
        });
        SerializedProperty typeProp = serializedObject.FindProperty("doorType");
        root.TrackPropertyValue(typeProp, _ =>
        {
            DoorController door = (DoorController)target;
            Undo.RecordObject(door, "Change door type");
            door.SpawnComponents();
            MarkDirty(door);
        });

        return root;
    }
    private static void MarkDirty(DoorController door)
    {
        EditorUtility.SetDirty(door);
        if (PrefabUtility.IsPartOfPrefabInstance(door))
            PrefabUtility.RecordPrefabInstancePropertyModifications(door);
    }
}

