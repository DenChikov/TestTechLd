using UnityEngine;

// Keeps the camera at the offset it was placed at in the editor, relative to the target.
public class CameraFollow : MonoBehaviour
{
    [SerializeField, Tooltip("Empty = object tagged Player")] private Transform target;
    [SerializeField] private float smoothTime = 0.15f;

    private Vector3 offset;
    private Vector3 velocity;

    private void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null) target = player.transform;
        }

        if (target == null)
        {
            Debug.LogError($"{name}: CameraFollow has no target", this);
            enabled = false;
            return;
        }

        offset = transform.position - target.position;
    }

    // LateUpdate: runs after the player has moved this frame
    private void LateUpdate()
    {
        Vector3 desired = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
    }
}
