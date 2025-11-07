using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public void LoadPrototype4()
    {
        SceneManager.LoadScene("Prototype 4");
    }

    public void LoadChallenge4()
    {
        SceneManager.LoadScene("Challenge 4");
    }

    void Update()
    {
        // ESC tuşu ile Menu'ye dönüş
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ReturnToMenu();
        }
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
