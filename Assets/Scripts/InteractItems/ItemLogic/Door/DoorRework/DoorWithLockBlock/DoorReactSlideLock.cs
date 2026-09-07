using UnityEngine;

public class DoorReactSlideLock :DoorReactSlide
{
    protected DoorLockBlock lockBlock;

    protected override void OnEnable()
    {
        base.OnEnable();
        lockBlock = GetComponent<DoorLockBlock>();
    }
    public override void React(float _animPos, float _duration)
    {
        if (lockBlock.DoorBlocked) return;
        if (lockBlock.DoorLocked) return;
        base.React(_animPos, _duration);
    }
}
