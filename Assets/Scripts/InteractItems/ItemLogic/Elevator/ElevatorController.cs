using System;
using System.Collections.Generic;
using System.Linq;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

public class ElevatorController : MonoBehaviour, IInteractable, ISetupZone
{
    [Header("Данные лифта")]
    [SerializeField, Range(0, 1000), Tooltip("Количество этажей")] 
    private int floorCount = 6;
    [SerializeField,Tooltip("Дистанция между этажами")] private float distanceBetweenFloor;
    [SerializeField] private float elevatorSpeed;
    [SerializeField, Tooltip("Скорость дверей, если они есть")] private float elevatorDoorSpeed;
    [SerializeField] private ElevatorType elevatorType;
    private Dictionary<int, float> floorDistanceDict = new Dictionary<int, float>();



    [Header("Данные для зон и взаимодействия")]
    [SerializeField,Tooltip("Зона взаимодействия снаружи лифта")] 
    private Vector3 sizeInteractZone = new Vector3(2f, 2f, 2f);
    [SerializeField,Tooltip("Данные для спавнов")] private InteractItemData interactData;
    [SerializeField, Tooltip("Отступ двери лифта от двери этажа")] private float pivotZ = 0.3f;
    private BoxCollider box;



    private ElevatorTypeReact elevatorReact;//move logic


#if UNITY_EDITOR
    public void SetupInteractZone()
    {
        Transform cabine = GetComponentsInChildren<Transform>(true)
            .FirstOrDefault(t => t.name == "Cabine");

        box = cabine.GetComponent<BoxCollider>();
        ((ISetupZone)this).SetupZone(cabine.gameObject, box, sizeInteractZone);
    }


    public void ElevatorPrefabSpawn() //spawn type elevator
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            GameObject child = transform.GetChild(i).gameObject;
            Undo.DestroyObjectImmediate(child);
        }
        ElevatorData data = interactData.elevatorDatas.FirstOrDefault(g => g.type == elevatorType);
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(data.prefab, transform);
        Undo.RegisterCreatedObjectUndo(instance, "Spawn elevator");
        AddDoors(data, instance);

    }

    private void AddDoors(ElevatorData _data, GameObject _instance)
    {
        Transform doorsParent = _instance.transform.Find("Doors"); // take root for door Elevator
        float prevY = interactData.doorPrefab.transform.localPosition.y;
        GameObject door = null;
        for (int i = 0; i < floorCount; i++)
        {
            if (_data.type == ElevatorType.DoorFloor || _data.type == ElevatorType.DoorAll)
                door = Instantiate(interactData.doorPrefab, doorsParent);
            else door = Instantiate(interactData.zoneNoneDoorPrefab, doorsParent);
            Vector3 pos = door.transform.localPosition;
            pos.z += pivotZ;
            pos.y = prevY;
            door.transform.localPosition = pos;
            prevY += distanceBetweenFloor;
        }
    }
#endif


    //activate panel
    public void Interact()
    {
        elevatorReact.React();
           
    }

    private void Start()
    {
        elevatorReact = GetComponentInChildren<ElevatorTypeReact>();
        elevatorReact.Configure(elevatorSpeed, elevatorDoorSpeed, distanceBetweenFloor, floorDistanceDict);
        DictWrite();
    }
    private void DictWrite()// dict value every floor
    {
        //for (int i = 0; i < floorCount; i++)
        //{
        //    int key = i;
        //    float value = key * distanceBetweenFloor;

        //    floorDistanceDict[key] = value;
        //}
        float baseY = elevatorReact.T.position.y;   // стартовая высота кабины

        for (int i = 0; i < floorCount; i++)
            floorDistanceDict[i] = baseY + i * distanceBetweenFloor;
    }

}
public enum ElevatorType
{
    DoorNone,
    DoorCabine,
    DoorFloor,
    DoorAll
}