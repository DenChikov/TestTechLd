using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

[CustomEditor(typeof(ElevatorController))]
public class ElevatorControllerEditor : Editor
{
    public override VisualElement CreateInspectorGUI()
    {
        VisualElement root = new VisualElement();
        InspectorElement.FillDefaultInspector(root, serializedObject, this);
        SerializedProperty floorProp = serializedObject.FindProperty("floorCount");
        root.TrackPropertyValue(floorProp, _ =>
        {
            ElevatorController floor = (ElevatorController)target;
            Undo.RecordObject(floor, "Change interact zone");
            floor.ElevatorPrefabSpawn();
            MarkDirty(floor);
        });

        SerializedProperty elevatorType = serializedObject.FindProperty("elevatorType");
        root.TrackPropertyValue(elevatorType, _ =>
        {
            ElevatorController elevatorType = (ElevatorController)target;
            Undo.RecordObject(elevatorType, "Change interact zone");
            elevatorType.ElevatorPrefabSpawn();
            MarkDirty(elevatorType);
        });

        SerializedProperty distanceBetweenFloor = serializedObject.FindProperty("distanceBetweenFloor");
        root.TrackPropertyValue(distanceBetweenFloor, _ =>
        {
            ElevatorController distanceBetweenFloor = (ElevatorController)target;
            Undo.RecordObject(distanceBetweenFloor, "Change interact zone");
            distanceBetweenFloor.ElevatorPrefabSpawn();
            MarkDirty(distanceBetweenFloor);
        });

        SerializedProperty interactZone = serializedObject.FindProperty("sizeInteractZone");
        root.TrackPropertyValue(interactZone, _ =>
        {
            ElevatorController interactZone = (ElevatorController)target;
            Undo.RecordObject(interactZone, "Change interact zone");
            interactZone.SetupInteractZone();
            MarkDirty(interactZone);
        });

        return root;
    }
    private static void MarkDirty(ElevatorController floor)
    {
        EditorUtility.SetDirty(floor);
    }

}
