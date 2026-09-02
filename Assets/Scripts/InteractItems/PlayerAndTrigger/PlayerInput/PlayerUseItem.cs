using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerUseItem : MonoBehaviour
{

    [SerializeField] protected float radusSphereReact;// React player in item
    [SerializeField] protected LayerMask mask;
    protected Collider[] colliders;
    protected Vector3 worldCenter;
    protected InputAction _interactAction;
    protected InputAction _interactActionSecond;

    protected CharacterController ch;

    [SerializeField, Tooltip("маска чтобы для слоя ключа")] 
    protected LayerMask maskForGetItem;//inventory item mask
    public bool key { get; private set; }// immitation inventory for door
    protected void OnEnable()
    {
        ch = GetComponent<CharacterController>();
        PlayerInput playerInput = GetComponent<PlayerInput>();
        _interactAction = playerInput.actions.FindAction("Interact");
        _interactAction.started += OnInteractPressed;
        _interactActionSecond = playerInput.actions.FindAction("Interact2");
        _interactActionSecond.started += OnSecondInteract;
    }
    protected void OnDisable()
    {
        _interactAction.started -= OnInteractPressed;
        _interactActionSecond.started -= OnSecondInteract;
    }
    protected void OnInteractPressed(InputAction.CallbackContext context)
    {
        UseItem();
    }
    private void OnSecondInteract(InputAction.CallbackContext context)// lockUnlock
    {
        worldCenter = transform.TransformPoint(ch.center);
        if (Physics.OverlapSphere(worldCenter, radusSphereReact, mask).Length > 0)
        {
            colliders = Physics.OverlapSphere(worldCenter, radusSphereReact, mask);

            foreach (Collider collider in colliders)
            {
                ILockable interactable = collider.GetComponentInParent<ILockable>();
                interactable.LockUnlock(key);
            }
        }
    }
    protected virtual void UseItem()
    {

        worldCenter = transform.TransformPoint(ch.center);
        if (Physics.OverlapSphere(worldCenter, radusSphereReact, mask).Length > 0)
        {
            colliders = Physics.OverlapSphere(worldCenter, radusSphereReact, mask);

            foreach (Collider collider in colliders)
            {
                IInteractable interactable = collider.GetComponentInParent<IInteractable>();
                interactable.Interact();
            }
        }
        if (Physics.OverlapSphere(worldCenter, radusSphereReact, maskForGetItem).Length > 0)
        {
            colliders = Physics.OverlapSphere(worldCenter, radusSphereReact, maskForGetItem);
            foreach (Collider collider in colliders)
            {
                IInteractable interactable = collider.GetComponentInParent<IInteractable>();
                interactable.Interact();
            }
            key = true;
        }
}
    //Debug 
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        if (Application.isPlaying)
        {
            worldCenter = transform.TransformPoint(ch.center);
            Gizmos.DrawSphere(worldCenter, radusSphereReact);
            Gizmos.DrawWireSphere(worldCenter, radusSphereReact);
        }

        else
        {
            Gizmos.DrawSphere(transform.position + Vector3.up * 0.8f, radusSphereReact);
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.8f, radusSphereReact);
        }



    }
}
