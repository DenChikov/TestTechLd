using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class ElevatorTypeReactDoor : ElevatorTypeReact
{
    protected ElevatorDoors elevatorDoors;
    [SerializeField] private float closeDelay = 2f;
    private bool closeHandled;
    protected override void Start()
    {
        base.Start();
        elevatorDoors = GetComponent<ElevatorDoors>();
    }
    public override void React()
    {
        base.React();
        if (playerFloor == cabineFloor && PlayerInside() == false)
        {
            elevatorDoors.OpenAt(playerFloor, durationDoor);
        }
    }
    protected override void Update()
    {
        base.Update();
        if (elevatorDoors == null) return;

        if (PlayerInside())
        {
            CancelInvoke(nameof(CloseDoors));
            closeHandled = false;
            return;
        }

        if (!closeHandled)
        {
            Invoke(nameof(CloseDoors), closeDelay);
            closeHandled = true;
        }
    }
    protected void CloseDoors()
    {
        elevatorDoors.CloseAll(durationDoor);
    }
    protected override void DoTweenChange(float _speedElevator, int _targetFloor,
    Dictionary<int, float> _floorDistance)
    {
        elevatorDoors.CloseAll(durationDoor);
        Move(_speedElevator, _targetFloor, _floorDistance).OnComplete(() =>
        {
            PlayerParametrs.Instance.player.transform.SetParent(null);
            p.move = false;
            elevatorDoors.OpenAt(_targetFloor,durationDoor);
        });
    }
}
