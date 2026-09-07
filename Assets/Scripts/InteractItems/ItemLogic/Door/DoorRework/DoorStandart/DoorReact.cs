using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class DoorReact : MonoBehaviour
{
    protected bool doorOpenClose;
    public bool DoorOpenClose => doorOpenClose;
    
    protected List<GameObject> listDoor = new List<GameObject>();
    protected Vector3[] oldStateDoor;//oldPos for return

    protected virtual void OnEnable()
    {
        foreach (Transform child in transform)
        {
            listDoor.Add(child.gameObject);
        }
        listDoor.Remove(transform.Find("Lock").gameObject);
        listDoor.Remove(transform.Find("Block").gameObject);
        CacheOldPos();
    }
    protected virtual void CacheOldPos()
    {
        oldStateDoor = new Vector3[listDoor.Count];
        for (int i = 0; i < listDoor.Count; i++)
            oldStateDoor[i] = listDoor[i].transform.localEulerAngles;
    }
    public virtual void React(float _animPos, float _duration)
    {
        UseDoor(_animPos, _duration);
    }
    protected virtual void UseDoor(float _animPos, float _duration)
    {
        foreach (var door in listDoor)
        {
            Vector3 toPlayer = PlayerParametrs.Instance.player.transform.position - door.transform.position;
            toPlayer.y = 0f;
            float front = Vector3.Dot(transform.forward, toPlayer);
            if (front > 0f && !doorOpenClose)
            {
                door.transform.DOLocalRotate(new Vector3(0, -_animPos, 0), _duration);
            }
            else if (front < 0f && !doorOpenClose)
            {
                door.transform.DOLocalRotate(new Vector3(0, _animPos, 0), _duration);
            }
            else if (doorOpenClose)
            {
                int i = listDoor.IndexOf(door);
                door.transform.DOLocalRotate(oldStateDoor[i], _duration);
            }
        }
        doorOpenClose = !doorOpenClose;
    }
}

