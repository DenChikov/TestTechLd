using System.Linq;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

public class DoorController : MonoBehaviour, IInteractable, ISetupZone
{
    [SerializeField] private DoorType doorType;
    [SerializeField] private Vector3 sizeInteractZone = new Vector3 (2f,2f,2f);
    [SerializeField] private InteractItemData interactData;
    private DoorReact doorReact;
    private DoorLockBlock doorLockBlock;

    //DoTweenParameters and door
    [Header("DoTween Parametrs")]
    [SerializeField, Tooltip("Поворот у 1 и 2 типа дверей")]
    private float animPos = 90.0f; // how change door DoTween Vector
    [SerializeField,Tooltip("Скорость анимации")] private float durationAnim = 1.0f; //anim speed
    [SerializeField] private bool doorBlocked;//door block
    [SerializeField] private bool doorLocked;//door block

    //editor
#if UNITY_EDITOR
    public void SetupInteractZone()
    {
        BoxCollider box = GetComponent<BoxCollider>();
        ((ISetupZone)this).SetupZone(gameObject, box, sizeInteractZone);
    }
    public void SpawnComponents()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            GameObject child = transform.GetChild(i).gameObject;
            Undo.DestroyObjectImmediate(child);
        }
        DoorData data = interactData.doorDatas.FirstOrDefault(g=> g.type == doorType);
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(data.prefab, transform);
        Undo.RegisterCreatedObjectUndo(instance, "Spawn door");
    }
#endif
    private void Start()
    {
        doorReact = GetComponentInChildren<DoorReact>();
        doorLockBlock = GetComponentInChildren<DoorLockBlock>();
        Lock();
        Block();
    }
    public void Interact()
    {
        doorReact.React(animPos,durationAnim);
    }
    public void LockUnlock(bool key)
    {
        doorLockBlock.LockUnlock(key, doorReact.DoorOpenClose);
    }
    private void Lock()
    {
        doorLockBlock.DoorLocked = doorLocked;
    }
    private void Block()
    {
        doorLockBlock.DoorBlocked = doorBlocked;
        doorLockBlock.Block();
    }

}
public enum DoorType
{
    OnePanel,
    TwoPanel,
    ThreePanel,
}

