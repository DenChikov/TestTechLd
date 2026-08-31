using UnityEngine;

public class PlayerUseItem : MonoBehaviour
{
    [SerializeField] private float radusSphereReact;// React player in item
    [SerializeField] private LayerMask mask;
    private InputSystem_Actions action;
    private Collider[] colliders;
    private void OnEnable()
    {
        action = new InputSystem_Actions();
        action.Player.Enable();
    }
    private void OnDisable()
    {
        action.Player.Disable();
    }
    private void Update()
    {
        UseItem();
    }
    private void UseItem()
    {
        if (action.Player.Interact.WasPressedThisFrame())
        {
            colliders = Physics.OverlapSphere(transform.position, radusSphereReact, mask);
            foreach(Collider collider in colliders)
            {
                collider.TryGetComponent<IInteractable>(out IInteractable interactable);
                interactable.Interact();
            }
        }

    }
    //Debug 
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0f, 1f, 0f, 0.3f); 

        Gizmos.DrawSphere(transform.position, radusSphereReact);

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, radusSphereReact);
    }
}
