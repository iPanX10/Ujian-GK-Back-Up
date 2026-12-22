using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TimeScore : MonoBehaviour
{
    public Text timeText;

    public static int waktuAkhir;       // waktu di map yang baru selesai, dibaca ScoreMenu
    public static string levelSelesai;  // nama scene map yang baru selesai

    private float waktu = 0f;           // mulai dari 0 di setiap map
    private bool berjalan = true;

    void Update()
    {
        if (!berjalan) return;

        waktu += Time.deltaTime;
        if (timeText != null)
            timeText.text = "Time: " + Mathf.FloorToInt(waktu);
    }

    public void Selesai()
    {
        if (!berjalan) return;
        berjalan = false;
        waktuAkhir = Mathf.FloorToInt(waktu);
        levelSelesai = SceneManager.GetActiveScene().name;
    }
}