using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ElevatorDoors : MonoBehaviour
{
    private DoorReact cabinDoor;           
    private List<DoorReact> floorDoors = new List<DoorReact>();




    private void Start()
    {
        cabinDoor = transform.Find("Cabine").GetComponentInChildren<DoorReact>();
        floorDoors = transform.Find("Doors").GetComponentsInChildren<DoorReact>().ToList();
    }
    public void CloseAll(float _doorSpeed) 
    {
        if(cabinDoor != null && cabinDoor.DoorOpenClose)
        {
            cabinDoor.React(0,_doorSpeed);
        }
        if(floorDoors != null)
        {
            foreach(DoorReact door in floorDoors)
            {
                if (door.DoorOpenClose)
                {
                    door.React(0,_doorSpeed);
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
        if (floorDoors != null)
        {
            if (!floorDoors[floor].DoorOpenClose)
            {
                floorDoors[floor].React(0,_doorSpeed);
            }
        }
    }
}
