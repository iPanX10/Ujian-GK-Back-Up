using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ScoreDisplay : MonoBehaviour
{
    void Start()
    {
        // CameraMovement mengunci kursor. Di menu harus dilepas supaya tombol bisa diklik
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        string teks = TimeScore.waktuAkhir.ToString();

        Text t = GetComponent<Text>();
        if (t != null) t.text = teks;

        TMP_Text tmp = GetComponent<TMP_Text>();
        if (tmp != null) tmp.text = teks;
    }

    // Tombol OK -> lanjut ke map berikutnya
    public void Lanjut()
    {
        string berikutnya = "MainMenu";
        if (TimeScore.levelSelesai == "GamePlay Char2") berikutnya = "GamePlay 2 Char2";
        else if (TimeScore.levelSelesai == "GamePlay 2 Char2") berikutnya = "GamePlay 3 Char2";
        SceneManager.LoadScene(berikutnya);
    }

    // Tombol restart -> ulangi map yang baru selesai
    public void Ulangi()
    {
        if (string.IsNullOrEmpty(TimeScore.levelSelesai))
            SceneManager.LoadScene("MainMenu");
        else
            SceneManager.LoadScene(TimeScore.levelSelesai);
    }

    // Tombol menu -> ke MainMenu
    public void KeMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}