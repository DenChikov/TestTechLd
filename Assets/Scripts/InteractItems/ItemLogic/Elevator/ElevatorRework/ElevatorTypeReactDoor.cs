using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class ElevatorTypeReactDoor : ElevatorTypeReact
{
    protected bool moving;
    protected ElevatorDoors elevatorDoors;
    [SerializeField] private float closeDelay = 2f;
    private bool closeHandled;
    protected override void Awake()
    {
        base.Awake();
        elevatorDoors = GetComponent<ElevatorDoors>();
        if (elevatorDoors == null)
            Debug.LogError($"{name}: ElevatorDoors component not found on this object", this);
    }
    public override void React()
    {
        base.React();
        if (elevatorDoors != null && playerFloor == cabineFloor && PlayerInside() == false)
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
        if (elevatorDoors != null) elevatorDoors.CloseAll(durationDoor);
    }
    protected override void DoTweenChange(float _speedElevator, int _targetFloor,
    Dictionary<int, float> _floorDistance)
    {
        if (moving) return;
        moving = true;

        if (elevatorDoors != null) elevatorDoors.CloseAll(durationDoor);

        DOVirtual.DelayedCall(durationDoor*3, () =>
        Move(_speedElevator, _targetFloor, _floorDistance).OnComplete(() =>
        {
            PlayerParametrs.Instance.player.transform.SetParent(null);
            p.move = false;
            if (elevatorDoors != null) elevatorDoors.OpenAt(_targetFloor, durationDoor);
            moving = false;
        }));
    }
}
