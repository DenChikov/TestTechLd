#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DrawGizmoCollision : MonoBehaviour
{
    [SerializeField, Tooltip("Прозрачность")] private float alpha = 0.5f;
    private List<BoxCollider> boxs = new List<BoxCollider>();

    private void OnDrawGizmos()
    {
        boxs = GetComponents<BoxCollider>().ToList();
        foreach(var box in boxs)
        {
            Matrix4x4 oldMatrix = Gizmos.matrix;
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = new Color(1,0,0,alpha);
            Gizmos.DrawCube(box.center, box.size);
            Gizmos.DrawWireCube(box.center, box.size);
            Gizmos.matrix = oldMatrix;
        }
    }
}
#endif
