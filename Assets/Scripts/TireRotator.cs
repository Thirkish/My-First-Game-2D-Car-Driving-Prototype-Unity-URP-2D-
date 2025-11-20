using UnityEngine;

public class TireRotator : MonoBehaviour
{
    public float rotationSpeed = 500f;
    private bool isRotating = false;
    private float direction = 1f;

    void Update()
    {
        if (isRotating)
            transform.Rotate(0, 0, rotationSpeed * direction * Time.deltaTime);
    }

    public void StartRotateForward()  { isRotating = true; direction = -1f; }
    public void StartRotateBackward() { isRotating = true; direction = 1f; }
    public void StopRotate()          { isRotating = false; }
}
