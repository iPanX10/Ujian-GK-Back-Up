using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void StartGame()
    {
        SceneManager.LoadScene("GamePlay");
    }

    public void LevelSelect()
    {
        SceneManager.LoadScene("LevelMenu");
    }
    
    
    public void QuitGame()
    {
        Application.Quit();
    }
}