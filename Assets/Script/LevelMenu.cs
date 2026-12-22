using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelMenu : MonoBehaviour
{
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Scene yang dibuka mengikuti karakter yang dipilih di Main Menu
    public void Easy()
    {
        SceneManager.LoadScene(PilihKarakter.NamaScene(1));
    }

    public void Normal()
    {
        SceneManager.LoadScene(PilihKarakter.NamaScene(2));
    }

    public void Nightmare()
    {
        SceneManager.LoadScene(PilihKarakter.NamaScene(3));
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