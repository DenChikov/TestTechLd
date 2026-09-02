using System.Linq;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

public class DoorController : MonoBehaviour, IInteractable, ILockable
{
    [SerializeField] private DoorType doorType;
    [SerializeField] private float sizeInteractZone = 2.0f;
    [SerializeField] private InteractItemData interactData;
    private DoorTypeOpen doorTypeOpen;


    //editor
#if UNITY_EDITOR
    public void SetupInteractZone()
    {
        BoxCollider box = FindInteractTrigger();
        gameObject.layer = LayerMask.NameToLayer("Interact");
        box.excludeLayers = LayerMask.GetMask("Player");
        if (box == null)
        {  
            box = gameObject.AddComponent<BoxCollider>();
            box.size = new Vector3(box.size.x, box.size.y, sizeInteractZone);
            box.isTrigger = true;
        }
        else
        {
            box.size = new Vector3(box.size.x, box.size.y, sizeInteractZone);
        }

    }
    private BoxCollider FindInteractTrigger()
    {
        BoxCollider[] boxes = GetComponents<BoxCollider>();
        for (int i = 0; i < boxes.Length; i++)
        {
            if (boxes[i].isTrigger)
                return boxes[i];
        }
        return null;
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
        doorTypeOpen = GetComponentInChildren<DoorTypeOpen>();
    }
    public void Interact()
    {
        doorTypeOpen.UseDoor();
    }
    public void LockUnlock(bool key)
    {
        doorTypeOpen.LockUnlock(key);
    }

}
public enum DoorType
{
    OnePanel,
    TwoPanel,
    ThreePanel,
}

