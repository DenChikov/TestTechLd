using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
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
        root.Add(new Button(() =>
        {
            DoorController door = (DoorController)target;
            Undo.RecordObject(door, "Spawn components");
            door.SpawnComponents();
            door.SetupInteractZone();
            MarkDirty(door);
        })
        { text = "Apply Component choose" });

        return root;
    }
    private static void MarkDirty(DoorController door)
    {
        EditorUtility.SetDirty(door);
        if (PrefabUtility.IsPartOfPrefabInstance(door))
            PrefabUtility.RecordPrefabInstancePropertyModifications(door);
    }
}

