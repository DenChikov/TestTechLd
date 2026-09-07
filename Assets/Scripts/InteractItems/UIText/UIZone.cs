using UnityEngine;

public class UIZone : MonoBehaviour
{
    [SerializeField] protected string textPlayerUI; // text for promt player interact

    protected virtual void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            UIInteract.InstanceUI.UIShow(textPlayerUI);
        }
    }
    protected virtual void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            UIInteract.InstanceUI.UIHide();
        }
    }
    private void OnDisable()
    {
        UIInteract.InstanceUI.UIHide();
    }
}
