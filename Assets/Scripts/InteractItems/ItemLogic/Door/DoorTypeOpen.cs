using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class DoorTypeOpen : MonoBehaviour
{
    //door 
    [SerializeField] protected bool doorLocked;
    [SerializeField] protected bool doorBlocked;
    protected bool doorOpen;


    [SerializeField] protected float durationAnim = 1.0f;
    [SerializeField, Tooltip("Поворот у 1 и 2 типа дверей, скейл у 3")] 
    protected float animAngleOrScale = 90.0f; 
    protected List<GameObject> listDoor = new List<GameObject>();

    protected Vector3[] closedStateDoor;




    protected void OnEnable()
    {
        foreach (Transform child in transform)
        {
            listDoor.Add(child.gameObject);
        }
        CacheClosedAngles();

    }
    protected virtual void CacheClosedAngles()
    {
        closedStateDoor = new Vector3[listDoor.Count];
        for (int i = 0; i < listDoor.Count; i++)
            closedStateDoor[i] = listDoor[i].transform.localEulerAngles;
    }
    public void LockUnlock(bool haveKey)
    {
        if (haveKey && !doorOpen)
        {
            doorLocked = !doorLocked;
        }
    }
    public virtual void UseDoor()
    {
        if (doorBlocked) return;
        if (doorLocked) return;
        
        foreach (var door in listDoor)
        {
            Vector3 toPlayer = PlayerParametrs.Instance.player.transform.position - door.transform.position;
            toPlayer.y = 0f;
            float front = Vector3.Dot(transform.forward, toPlayer);
            if (front > 0f && !doorOpen)
            {
                door.transform.DOLocalRotate(new Vector3(0, -animAngleOrScale, 0), durationAnim);
            }
            else if (front < 0f && !doorOpen)
            {
                door.transform.DOLocalRotate(new Vector3(0, animAngleOrScale, 0), durationAnim);
            }
            else if (doorOpen)
            {
                int i = listDoor.IndexOf(door);
                door.transform.DOLocalRotate(closedStateDoor[i], durationAnim);
            }
        }
        doorOpen = !doorOpen;
    }

}
