using UnityEngine;

public class AutoInteract : MonoBehaviour
{
    [SerializeField] private bool interactExit; // OnTriggerExit interact
    private IInteractable interactable;
    private PlayerUseItem volumeZone;//включено ли взаимодействие по зоне или по кнопке

    private void Start()
    {
        interactable = GetComponentInParent<IInteractable>();
        volumeZone = PlayerParametrs.Instance.player.gameObject.GetComponent<PlayerUseItem>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && volumeZone.VolumeZone)
        {
            interactable?.Interact();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && volumeZone.VolumeZone && interactExit)
        {
            interactable?.Interact();
        }
    }
}
