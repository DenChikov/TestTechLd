using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using StarterAssets;


#if UNITY_EDITOR
using UnityEditor;
#endif

public class StairController : MonoBehaviour, IInteractable
{
    [Header("Movement Parametrs")]
    [SerializeField] private float speedMoveUp; // speed up move stair
    [SerializeField] private float speedMoveDown; // speed down move stair

    [Header("Высота лестницы")]
    [SerializeField] private float heightStair;
    [SerializeField, Tooltip("Префаб ступеньки")] private GameObject step;
    [SerializeField, HideInInspector] private List<GameObject> steps = new List<GameObject>();

    [Header("Корректировка начальных точек на землю ")]
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float rayStartOffset = 1f;
    [SerializeField] private float rayLength = 10f;


    private List<Vector3> pathPoints = new List<Vector3>();// dots between steps
    private Transform dotA;// start point
    private Transform dotB; // end point

    //player parametrs for use
    private CharacterController ch; // player height
    private StarterAssetsInputs input;
    private float sprintPlayer = 1;// use sprint
    private bool isMoving = false;//fix double activate stair moving

    private void Start()
    {
        ch = PlayerParametrs.Instance.player.GetComponent<CharacterController>();
        input = PlayerParametrs.Instance.player.GetComponent<StarterAssetsInputs>();
        if (transform.childCount >= 2)
        {
            dotA = transform.Find("dotA").gameObject.transform;
            dotB = transform.Find("dotB").gameObject.transform;

        }
    }
    public void Interact()
    {
        StairLogic();
    }
    private void StairLogic()
    {
        if (isMoving) { return; }
        GameObject player = PlayerParametrs.Instance.player;
        BuildPath(player);
        StartCoroutine(InteractCoroutine(player));
    }
    private void BuildPath(GameObject player)
    {
        float centerTransformY = ch.height / 2 - ch.center.y; // correct if center pivot down
        pathPoints.Clear();
        if (dotA == null || dotB == null) return;
        pathPoints.Add(dotA.position);
        for (int i = 2; i < transform.childCount; i++)
        {
            Transform stepTransform = transform.GetChild(i);
            float stepHalfHeight = stepTransform.transform.localScale.y*0.5f;
            Vector3 localEdge = new Vector3(stepTransform.transform.localPosition.x - stepTransform.transform.localScale.x * 0.5f,
                stepTransform.transform.localPosition.y + (stepHalfHeight + centerTransformY),
                stepTransform.transform.localPosition.z);
            pathPoints.Add(transform.TransformPoint(localEdge));
        }
        pathPoints.Add(dotB.position);
        pathPoints[0] = GroundPoint(dotA, centerTransformY);
        pathPoints[^1] = GroundPoint(dotB, centerTransformY);
    }
    private Vector3 GroundPoint(Transform dot, float playerOffsetY)
    {
        Vector3 origin = dot.position + Vector3.up * rayStartOffset;

        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, rayLength, groundMask))
            return new Vector3(dot.position.x, hit.point.y + playerOffsetY, dot.position.z);

        return dot.position;   
    }
    IEnumerator InteractCoroutine(GameObject player)
    {
        isMoving = true;
        bool goUp = (Vector3.Distance(player.transform.position, dotA.position) <
                Vector3.Distance(player.transform.position, dotB.position));
        ThirdPersonController p = player.GetComponent<ThirdPersonController>();
        p.move = true;

        if (goUp)
        {
            int i = 0;
            while (i < pathPoints.Count)
            {
                sprintPlayer = input.sprint ? p.SprintSpeed / p.MoveSpeed : 1f;
                player.transform.position = Vector3.MoveTowards(
                    player.transform.position,
                    pathPoints[i],
                    speedMoveUp * sprintPlayer * Time.deltaTime);

                if (Vector3.Distance(player.transform.position, pathPoints[i]) <= 0.05f)
                {
                    i++;
                }
                yield return null;
            }
        }
        else
        {
            int i = pathPoints.Count - 1;
            while (i >= 0)
            {
                sprintPlayer = input.sprint ? p.SprintSpeed / p.MoveSpeed   : 1f;
                player.transform.position = Vector3.MoveTowards(
                    player.transform.position,
                    pathPoints[i],
                    speedMoveDown * sprintPlayer * Time.deltaTime);

                if (Vector3.Distance(player.transform.position, pathPoints[i]) <= 0.05f)
                {
                    i--;
                }
                yield return null;
            }
        }

        isMoving = false;
        p.move = false;
    }

    //height logic
#if UNITY_EDITOR
    public void ChangeHeight()
    {
        Undo.SetCurrentGroupName("Change Stair Height");
        int undoGroup = Undo.GetCurrentGroup();
        Undo.RecordObject(this, "Change Stair Height");

        float amountStep = heightStair / step.transform.localScale.y;
        amountStep = Mathf.CeilToInt(amountStep);


        for (int i = transform.childCount - 1; i >= 2; i--)
            Undo.DestroyObjectImmediate(transform.GetChild(i).gameObject);
        steps.Clear();

        for (int i = 0; i < amountStep; i++)
        {
            GameObject obj = Instantiate(step, transform);
            Undo.RegisterCreatedObjectUndo(obj, "Create Stair Step");
            steps.Add(obj);
            if (i == 0)
            {
                steps[i].transform.localPosition = new Vector3(0,
                    steps[i].transform.localScale.y / 2, 0);
            }
            else
            {
                steps[i].transform.localPosition = new Vector3
                    (steps[i - 1].transform.localPosition.x + steps[i - 1].transform.localScale.x,
                    steps[i - 1].transform.localPosition.y + steps[i - 1].transform.localScale.y,
                    0);
            }
        }
        //add collider for interact player
        UpdateStepColliders(steps[0], steps[^1]);

        Undo.CollapseUndoOperations(undoGroup);
    }
    // add collider and layer for steps can interact player
    private void UpdateStepColliders(params GameObject[] targetSteps)
    {
        BoxCollider[] existingColliders = this.gameObject.GetComponents<BoxCollider>();
        foreach (BoxCollider oldCollider in existingColliders)
        {
            Undo.DestroyObjectImmediate(oldCollider);
        }
        foreach (GameObject stepObj in targetSteps)
        {
            BoxCollider box = Undo.AddComponent<BoxCollider>(this.gameObject);
            box.size = new Vector3(stepObj.transform.localScale.x, 5, stepObj.transform.localScale.z);
            box.center = new Vector3(
                stepObj.transform.localPosition.x,
                stepObj.transform.localPosition.y + box.size.y / 2,
                stepObj.transform.localPosition.z);
            BoxCollider boxInteract = Undo.AddComponent<BoxCollider>(this.gameObject);
            boxInteract.size = new Vector3(3, 5, stepObj.transform.localScale.z);
            boxInteract.center = box.center;
            boxInteract.isTrigger = true;
        }
    }
#endif
    // debug
    private void OnDrawGizmos()
    {
        if (pathPoints != null && pathPoints.Count > 0)
        {
            Gizmos.color = Color.green;

            // ������ ����� �� ������ �����
            for (int i = 0; i < pathPoints.Count; i++)
            {
                Gizmos.DrawSphere(pathPoints[i], 0.15f);
            }
            // ������ ����� ����� �������
            for (int i = 0; i < pathPoints.Count - 1; i++)
            {
                Gizmos.DrawLine(pathPoints[i], pathPoints[i + 1]);
            }
        }
    }
}
