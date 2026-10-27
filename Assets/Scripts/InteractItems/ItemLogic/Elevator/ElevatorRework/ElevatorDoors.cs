using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ElevatorDoors : MonoBehaviour
{
    private DoorReact cabinDoor;
    private List<DoorReact> floorDoors = new List<DoorReact>();




    private void Awake()
    {
        Transform cabine = transform.Find("Cabine");
        if (cabine != null)
            cabinDoor = cabine.GetComponentInChildren<DoorReact>();

        Transform doors = transform.Find("Doors");
        if (doors != null)
            floorDoors = doors.GetComponentsInChildren<DoorReact>()
                .OrderBy(d => d.transform.position.y)
                .ToList();
    }
    public void CloseAll(float _doorSpeed)
    {
        if (cabinDoor != null && cabinDoor.DoorOpenClose)
        {
            cabinDoor.React(0, _doorSpeed);
        }
        if (floorDoors != null)
        {
            foreach (DoorReact door in floorDoors)
            {
                if (door.DoorOpenClose)
                {
                    door.React(0, _doorSpeed);
                }
            }
        }
    }
    public void OpenAt(int floor, float _doorSpeed)
    {
        if (cabinDoor != null && !cabinDoor.DoorOpenClose)
        {
            cabinDoor.React(0, _doorSpeed);
        }
        if (floorDoors != null && floor >= 0 && floor < floorDoors.Count)
        {
            if (!floorDoors[floor].DoorOpenClose)
            {
                floorDoors[floor].React(0, _doorSpeed);
            }
        }
    }
}
