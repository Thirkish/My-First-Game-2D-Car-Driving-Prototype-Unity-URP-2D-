using UnityEngine;

public class RoadLineLooper : MonoBehaviour
{
    public float lineSpeed = 3f;
    public float resetPositionX = -3f;
    public float startPositionX = 2.2f;

    private int moveDirection = 0; // 0 = stopped, +1 = forward (left), -1 = backward (right)

    void Update()
    {
        if (moveDirection != 0)
        {
            transform.Translate(Vector3.left * lineSpeed * moveDirection * Time.deltaTime);
            Debug.Log("Line moving: " + gameObject.name);

            // Forward looping
            if (moveDirection > 0 && transform.position.x <= resetPositionX)
            {
                Debug.Log("Forward loop triggered: " + gameObject.name);
                Vector3 pos = transform.position;
                pos.x = startPositionX;
                transform.position = pos;
            }
            // Backward looping
            else if (moveDirection < 0 && transform.position.x >= startPositionX)
            {
                Debug.Log("Backward loop triggered: " + gameObject.name);
                Vector3 pos = transform.position;
                pos.x = resetPositionX;
                transform.position = pos;
            }
        }
    }

    public void StartMoveForward()  { moveDirection = 1; }
    public void StartMoveBackward() { moveDirection = -1; }
    public void StopMove()          { moveDirection = 0; }
}
