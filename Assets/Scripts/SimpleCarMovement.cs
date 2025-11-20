using UnityEngine;

public class SimpleCarMovement : MonoBehaviour
{
    public float speed = 5f;

    public void MoveForward()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime); // Change Vector3.right if "forward" is a different direction
    }

    public void MoveBackward()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime); // Change Vector3.left if "backward" is a different direction
    }
}
