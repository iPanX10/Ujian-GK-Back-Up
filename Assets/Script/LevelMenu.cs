using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelMenu : MonoBehaviour
{
    
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void Easy()
    {
        SceneManager.LoadScene("GamePlay");
    }
    public void Normal()
    {
        SceneManager.LoadScene("GamePlay2");
    }
    
    public void Nightmare()
    {
        SceneManager.LoadScene("GamePlay 3");
    }

    public void Back()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}