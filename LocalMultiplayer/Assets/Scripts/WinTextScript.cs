using UnityEngine;
using UnityEngine.SceneManagement;

public class WinTextScript : MonoBehaviour
{

    int waitTime = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (waitTime > 200)
        {
            SceneManager.LoadScene("Lobby");
        }
        waitTime++;
    }
}
