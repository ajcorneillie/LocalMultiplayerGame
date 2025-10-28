using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelScript : MonoBehaviour
{

    [SerializeField] GameObject player1;
    [SerializeField] GameObject player2;
    [SerializeField] GameObject p1WinText;
    [SerializeField] GameObject p2WinText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        p1WinText.SetActive(false);
        p2WinText.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("Lobby");
        }
    }

    public void PlayerDeath(GameObject player)
    {
        if (player == player1)
        {
            p2WinText.SetActive(true);
        }
        else if (player == player2)
        {
            p1WinText.SetActive(true);
        }
    }
}
