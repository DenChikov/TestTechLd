using DG.Tweening;
using UnityEngine;

public class DoorReactSlide : DoorReact
{
    protected Sequence doorSequence;
    protected float[] oldPosX;
    public override void React(float _animPos, float _duration)
    {
        base.React(0, _duration);
    }

    protected override void CacheOldPos()
    {
        oldStateDoor = new Vector3[listDoor.Count];
        oldPosX = new float[listDoor.Count];
        for (int i = 0; i < listDoor.Count; i++)
        {
            oldStateDoor[i] = listDoor[i].transform.localScale;
            oldPosX[i] = listDoor[i].transform.localPosition.x;
        }
    }
    protected override void UseDoor(float _animPos, float _duration)
    {
        if (doorSequence != null && doorSequence.IsActive() && doorSequence.IsPlaying()) return;
        doorSequence = DOTween.Sequence();

        int start = doorOpenClose ? listDoor.Count - 1 : 0;
        int step = doorOpenClose ? -1 : 1;
        for (int n = 0; n < listDoor.Count; n++)
        {
            int i = start + n * step;
            Transform door = listDoor[i].transform;
            if (doorOpenClose)
            {
                doorSequence.Append(door.transform.DOScaleX(oldStateDoor[i].x, _duration)
                    .SetEase(Ease.InOutQuad));
                doorSequence.Join(door.transform.DOLocalMoveX(oldPosX[i], _duration)
                    .SetEase(Ease.InOutQuad));
            }
            else
            {
                doorSequence.Append(door.transform.DOScaleX(_animPos, _duration)
                    .SetEase(Ease.InOutQuad));
                doorSequence.Join(door.transform.DOLocalMoveX(0, _duration).SetEase(Ease.InOutQuad));
            }
        }
        doorOpenClose = !doorOpenClose;
    }
}
