using System;
using UnityEngine;
using UnityEngine.UIElements;


[CreateAssetMenu(fileName = "InteracData", menuName = "InteractItemData")]
public class InteractItemData : ScriptableObject
{
    [Header("door parametrs")]
    public DoorData[] doorDatas;

    [Header("elevator parametrs")]
    public ElevatorData[] elevatorDatas;
    public GameObject doorPrefab;
    public GameObject zoneNoneDoorPrefab;


    [Header("RootComponents for spawn")]
    [Header("Stair")]
    public GameObject stairController;
    [Header("Door")]
    public GameObject doorController;
    [Header("Elevator")]
    public GameObject elevatorController;

    public GameObject[] EditorRootPrefabs()
    {
        return new[] { stairController, doorController, elevatorController };
    }
}
[Serializable]
public class DoorData
{
    public DoorType type;
    public GameObject prefab;
}
[Serializable]
public class ElevatorData
{
    public ElevatorType type;
    public GameObject prefab;
}