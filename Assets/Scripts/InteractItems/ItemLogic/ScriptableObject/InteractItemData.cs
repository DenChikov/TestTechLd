using System;
using UnityEngine;


[CreateAssetMenu(fileName = "InteracData", menuName = "InteractItemData")]
public class InteractItemData : ScriptableObject
{
    [Header("door parametrs")]
    public DoorData[] doorDatas;
    public GameObject doorController;

    [Header("stair parametrs")]
    public StairData[] stairDatas;

    [Header("elevator parametrs")]
    public ElevatorData[] elevatorDatas;
}
[Serializable]
public class DoorData
{
    public DoorType type;
    public GameObject prefab;
}
[Serializable]
public class StairData
{
    public GameObject prefab;
}
[Serializable]
public class ElevatorData
{
    public GameObject prefab;
}