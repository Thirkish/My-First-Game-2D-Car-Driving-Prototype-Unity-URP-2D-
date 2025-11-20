using UnityEngine;

public class BackwardArrowButton : MonoBehaviour
{
    public TireRotator tire1;
    public TireRotator tire2;
    public RoadLineLooper[] lines;

    void OnMouseDown()
    {
        if (tire1 != null) tire1.StartRotateBackward();
        if (tire2 != null) tire2.StartRotateBackward();

        foreach (var line in lines)
            if (line != null) line.StartMoveBackward();
    }

    void OnMouseUp()
    {
        if (tire1 != null) tire1.StopRotate();
        if (tire2 != null) tire2.StopRotate();

        foreach (var line in lines)
            if (line != null) line.StopMove();
    }
}
