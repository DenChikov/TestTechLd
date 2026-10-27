using DG.Tweening;
using StarterAssets;
using System.Collections.Generic;
using UnityEngine;

public class ElevatorTypeReact : MonoBehaviour
{
    protected ThirdPersonController p;//off move
    protected Transform t;
    public Transform T => t;
    protected Tween moveTween;//Tween 
    protected bool withPlayer;//player in Cabine

    protected int playerFloor;
    protected int cabineFloor;

    protected bool uiVisible;


    protected float durationDoor;//speed door anim
    protected float durationElevator;//speed elevator
    protected float distanceBetweenFloor;
    protected Dictionary<int, float> floorDistance; //floor long

    protected float baseY;//zero floor

    protected BoxCollider box;//cabine zone, cached once
    private int playerMask;

    // Awake runs before any Start, so ElevatorController.Start can safely read T
    protected virtual void Awake()
    {
        playerMask = LayerMask.GetMask("Player");

        t = transform.Find("Cabine");
        if (t == null)
        {
            Debug.LogError($"{name}: child object 'Cabine' not found", this);
            enabled = false;
            return;
        }

        box = t.GetComponent<BoxCollider>();
        if (box == null)
            Debug.LogError($"{name}: 'Cabine' has no BoxCollider (run Setup Interact Zone)", this);

        baseY = t.position.y;
    }

    // player lives on another object, its singleton is ready only after all Awakes
    protected virtual void Start()
    {
        p = PlayerParametrs.Instance.player.GetComponent<ThirdPersonController>();
    }

    protected virtual void Update()
    {
        if(PlayerInside() != true)
        {
            if (uiVisible)
            {
                ElevatorUI.Instance.Hide();
                uiVisible = false;
            }
        }
    }

    public void Configure(float _durationElevator, float _durationDoor, float _distanceBetweenFloor,
        Dictionary<int, float> _floorDistance)
    {
        durationDoor = _durationDoor;
        durationElevator = _durationElevator;
        distanceBetweenFloor = _distanceBetweenFloor;
        floorDistance = _floorDistance;
    }
    public virtual void React()
    {
        TargetFloor(distanceBetweenFloor);
        if (playerFloor != cabineFloor && PlayerInside() != true)
            DoTweenChange(durationElevator, playerFloor, floorDistance);
        if (PlayerInside() == true)
        {
            uiVisible = true;

            if (uiVisible)
                ElevatorUI.Instance.Show(
                    floorDistance.Count - 1,
                    floor => DoTweenChange(durationElevator, floor, floorDistance));
            else
                ElevatorUI.Instance.Hide(); 
        }
    }
    protected virtual Tween Move(float _speedElevator, int _targetFloor, 
        Dictionary<int, float> floorDistance)
    {
        if (!moveTween.IsActive())
        {
            if (withPlayer)
            {
                PlayerParametrs.Instance.player.transform.SetParent(t, true);
                p.move = true;
            }
            moveTween = t.DOMoveY(floorDistance[_targetFloor], _speedElevator).SetSpeedBased();
        }
        return moveTween;
    }
    protected virtual void DoTweenChange(float _speedElevator, int _targetFloor, 
        Dictionary<int, float> _floorDistance)
    {
        Move(_speedElevator, _targetFloor, _floorDistance).OnComplete(() =>
        {
            PlayerParametrs.Instance.player.transform.SetParent(null);
            p.move = false;
        });
    }
    protected void TargetFloor(float _distanceBetweenFloor) //targetFloor move towadrs player or stay
    {
        float playerY = PlayerParametrs.Instance.player.transform.position.y;
        float cabineY = t.position.y;

        playerFloor = Mathf.RoundToInt((playerY - baseY) / _distanceBetweenFloor);
        cabineFloor = Mathf.RoundToInt((cabineY - baseY) / _distanceBetweenFloor);
    }
    protected bool PlayerInside() //player in cabine
    {
        if (box == null) return false;

        bool inside = Physics.CheckBox(box.bounds.center, box.bounds.extents, transform.rotation,
             playerMask);
        withPlayer = inside;
        return withPlayer;
    }

}
