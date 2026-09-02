using DG.Tweening;
using Unity.Mathematics;
using UnityEngine;

public class DoorTypeOpenSlide : DoorTypeOpen
{
    [SerializeField, Tooltip("значение до которого будет уменьшаться раздвижные двери")] 
    private Sequence doorSequence;
    private float[] oldPosX;

    protected override void CacheClosedAngles()
    {
        closedStateDoor = new Vector3[listDoor.Count];
        oldPosX = new float[listDoor.Count];
        for (int i = 0; i < listDoor.Count; i++)
        {
            closedStateDoor[i] = listDoor[i].transform.localScale;
            oldPosX[i] = listDoor[i].transform.localPosition.x;
        }
    }
    public override void UseDoor()
    {
        if (doorBlocked) return;
        if (doorLocked) return;

        doorSequence?.Kill();
        doorSequence = DOTween.Sequence();

        int start = doorOpen ? listDoor.Count - 1 : 0;
        int step = doorOpen ? -1 : 1;
        for (int n = 0; n < listDoor.Count; n++)
        {
            int i = start + n * step;
            Transform door = listDoor[i].transform;
            if (doorOpen)
            {
                doorSequence.Append(door.transform.DOScaleX(closedStateDoor[i].x, durationAnim)
                    .SetEase(Ease.InOutQuad));
                doorSequence.Join(door.transform.DOLocalMoveX(oldPosX[i], durationAnim)
                    .SetEase(Ease.InOutQuad));
            }
            else
            {
                doorSequence.Append(door.transform.DOScaleX(animAngleOrScale, durationAnim)
                    .SetEase(Ease.InOutQuad));
                doorSequence.Join(door.transform.DOLocalMoveX(0, durationAnim).SetEase(Ease.InOutQuad));
            }
        }
        doorOpen = !doorOpen;
    }
}
