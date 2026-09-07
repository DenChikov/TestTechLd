using UnityEngine;

public class DoorUIZone : UIZone
{
    [SerializeField] private string lockText = "Запереть · Отпереть";

    protected override void OnTriggerEnter(Collider other)
    {
        base.OnTriggerEnter(other);
        if (other.CompareTag("Player"))
            UIInteract.InstanceUI.LockShow(lockText);
    }

    protected override void OnTriggerExit(Collider other)
    {
        base.OnTriggerExit(other);
        if (other.CompareTag("Player"))
            UIInteract.InstanceUI.LockHide();
    }
}
