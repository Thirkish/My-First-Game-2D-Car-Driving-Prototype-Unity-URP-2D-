using UnityEngine;
using UnityEngine.SceneManagement;

public class SplashScreenController : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // detects touch or mouse click
        {
            SceneManager.LoadScene("car");
        }
    }
}
