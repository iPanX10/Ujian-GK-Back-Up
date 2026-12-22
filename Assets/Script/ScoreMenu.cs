using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ScoreMenu : MonoBehaviour
{
    [Header("Tombol (drag dari Hierarchy, kosongkan = dicari otomatis lewat nama)")]
    public Button tombolNext;     // tombol OK / NEXT -> map berikutnya
    public Button tombolLevel;    // tombol ke menu level
    public Button tombolRetry;    // tombol ulang map

    [Header("Teks skor (drag objek Score, kosongkan = dicari otomatis)")]
    public GameObject objekScore;

    [Header("Nama scene")]
    public string sceneMenuLevel = "LevelMenu";
    public string sceneMenuLevelChar2 = "LevelMenuChar2";
    public string sceneMainMenu = "MainMenu";

    void Start()
    {
        // CameraMovement mengunci kursor. Di menu harus dilepas supaya tombol bisa diklik
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Cari otomatis kalau slot di Inspector dikosongkan
        tombolNext  = CariTombol(tombolNext,  "NEXT");
        tombolLevel = CariTombol(tombolLevel, "go menu level");
        tombolRetry = CariTombol(tombolRetry, "Retry");

        if (objekScore == null)
        {
            Transform t = transform.Find("Score");
            if (t != null) objekScore = t.gameObject;
        }

        TampilkanSkor();

        if (tombolNext != null)  tombolNext.onClick.AddListener(NextMap);
        if (tombolLevel != null) tombolLevel.onClick.AddListener(KeMenuLevel);
        if (tombolRetry != null) tombolRetry.onClick.AddListener(UlangiMap);
    }

    Button CariTombol(Button sudahDiisi, string nama)
    {
        if (sudahDiisi != null) return sudahDiisi;

        Transform t = transform.Find(nama);
        Button b = (t != null) ? t.GetComponentInChildren<Button>(true) : null;

        if (b == null)
            Debug.LogWarning("ScoreMenu: tombol '" + nama + "' tidak ditemukan. Drag manual ke slot di Inspector.");
        return b;
    }

    void TampilkanSkor()
    {
        if (objekScore == null)
        {
            Debug.LogWarning("ScoreMenu: objek Score tidak ditemukan.");
            return;
        }

        string teks = TimeScore.waktuAkhir.ToString();

        Text t = objekScore.GetComponent<Text>();
        if (t != null) t.text = teks;

        TMP_Text tmp = objekScore.GetComponent<TMP_Text>();
        if (tmp != null) tmp.text = teks;
    }

    // Tombol OK / NEXT -> lanjut ke map berikutnya (mengenali set biasa dan set Char2)
    public void NextMap()
    {
        string berikutnya;
        switch (TimeScore.levelSelesai)
        {
            case "GamePlay":         berikutnya = "GamePlay2";         break;
            case "GamePlay2":        berikutnya = "GamePlay 3";        break;
            case "GamePlay Char2":   berikutnya = "GamePlay 2 Char2"; break;
            case "GamePlay 2 Char2": berikutnya = "GamePlay 3 Char2"; break;
            default:                 berikutnya = sceneMainMenu;       break;  // map terakhir
        }
        SceneManager.LoadScene(berikutnya);
    }

    // Tombol level -> ke menu level
    public void KeMenuLevel()
    {
        bool char2 = !string.IsNullOrEmpty(TimeScore.levelSelesai) && TimeScore.levelSelesai.Contains("Char2");
        SceneManager.LoadScene(char2 ? sceneMenuLevelChar2 : sceneMenuLevel);
    }

    // Tombol retry -> ulangi map yang baru selesai
    public void UlangiMap()
    {
        if (string.IsNullOrEmpty(TimeScore.levelSelesai))
            SceneManager.LoadScene(sceneMainMenu);
        else
            SceneManager.LoadScene(TimeScore.levelSelesai);
    }
}
