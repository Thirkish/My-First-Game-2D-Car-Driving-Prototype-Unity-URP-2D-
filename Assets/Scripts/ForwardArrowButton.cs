using UnityEngine;

public class ForwardArrowButton : MonoBehaviour
{
    public TireRotator tire1;
    public TireRotator tire2;
    public RoadLineLooper[] lines; // Assign your road lines in Inspector

    void OnMouseDown()
    {
        if (tire1 != null) tire1.StartRotateForward();
        if (tire2 != null) tire2.StartRotateForward();

        foreach (var line in lines)
            if (line != null) line.StartMoveForward();
    }

    void OnMouseUp()
    {
        if (tire1 != null) tire1.StopRotate();
        if (tire2 != null) tire2.StopRotate();

        foreach (var line in lines)
            if (line != null) line.StopMove();
    }
}
