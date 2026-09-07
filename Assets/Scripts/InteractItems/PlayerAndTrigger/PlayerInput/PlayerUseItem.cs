using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerUseItem : MonoBehaviour
{

    [SerializeField] private float radusSphereReact;// React player in item
    [SerializeField] private LayerMask mask;
    [SerializeField] private bool volumeZone;
    public bool VolumeZone => volumeZone;

    private Collider[] colliders;
    private Vector3 worldCenter;
    private InputAction _interactAction;
    private InputAction _interactActionSecond;

    private CharacterController ch;

    [SerializeField, Tooltip("маска чтобы для слоя ключа")]
    private LayerMask maskForGetItem;//inventory item mask
    public bool key { get; private set; }// immitation inventory for door
    private void OnEnable()
    {
        ch = GetComponent<CharacterController>();
        PlayerInput playerInput = GetComponent<PlayerInput>();
        _interactAction = playerInput.actions.FindAction("Interact");
        _interactAction.started += OnInteractPressed;
        _interactActionSecond = playerInput.actions.FindAction("Interact2");
        _interactActionSecond.started += OnSecondInteract;
    }
    private void OnDisable()
    {
        _interactAction.started -= OnInteractPressed;
        _interactActionSecond.started -= OnSecondInteract;
    }
    private void OnInteractPressed(InputAction.CallbackContext context)
    {
        if (!volumeZone)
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
                DoorController interactable = collider.GetComponentInParent<DoorController>();
                interactable.LockUnlock(key);
            }
        }
    }
    private void UseItem()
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
