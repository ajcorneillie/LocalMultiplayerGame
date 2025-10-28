using UnityEngine;
using UnityEngine.SceneManagement;

public class LobbyStart : MonoBehaviour
{
    bool p1Ready = false;
    bool p2Ready = false;

    [SerializeField] GameObject p1;
    [SerializeField] GameObject p2;

    float checkDistance = 7;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector3.Distance(transform.position, p1.transform.position) <= checkDistance)
        {
            p1Ready = true;
        }
        else
        {
            p1Ready = false;
        }

        if (Vector3.Distance(transform.position, p2.transform.position) <= checkDistance)
        {
            p2Ready = true;
        }
        else
        {
            p2Ready = false;
        }

        if (p1Ready && p2Ready)
        {
            SceneManager.LoadScene("Level1");
        }
    }
}
