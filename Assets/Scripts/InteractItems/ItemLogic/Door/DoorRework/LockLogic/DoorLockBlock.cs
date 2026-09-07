using UnityEngine;

public class DoorLockBlock : MonoBehaviour
{
    protected bool doorLocked;
    protected bool doorBlocked;
    public bool DoorBlocked
    {
        get { return doorBlocked; }
        set { doorBlocked = value;  }
    }
    public bool DoorLocked
    {
        get { return doorLocked; }
        set { doorLocked = value; }
    }

    protected GameObject visualStatusDoorLocked;
    protected GameObject visualStatusDoorBlocked;

    private void OnEnable()
    {
        visualStatusDoorLocked = transform.Find("Lock").gameObject;
        visualStatusDoorBlocked = transform.Find("Block").gameObject;
        Block();
    }
    public bool LockUnlock(bool haveKey, bool _doorOpenClose)
    {
        if (haveKey && !_doorOpenClose)
        {
            doorLocked = !doorLocked;
        }
        if (doorLocked) visualStatusDoorLocked.SetActive(true);
        else visualStatusDoorLocked.SetActive(false);

        return doorLocked;
    }
    public void Block()
    {
        if (doorBlocked) 
            visualStatusDoorBlocked.SetActive(true);
        else 
            visualStatusDoorBlocked.SetActive(false);
        if (doorLocked)
            visualStatusDoorLocked.SetActive(true);
        else
            visualStatusDoorLocked.SetActive(false);
    }
}
