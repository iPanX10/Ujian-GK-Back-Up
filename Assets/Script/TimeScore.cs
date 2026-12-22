using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TimeScore : MonoBehaviour
{
    public Text timeText;

    public static int waktuAkhir;       // waktu di map yang baru selesai, dibaca ScoreMenu
    public static string levelSelesai;  // nama scene map yang baru selesai
    public static int waktuTerbaik;     // waktu terbaik map yang baru selesai (0 = tidak ada)
    public static bool rekorBaru;       // true kalau waktu ini mengalahkan rekor sebelumnya
    public static int jumlahJatuh;      // berapa kali karakter jatuh di map ini (direset tiap map dimulai)

    private float waktu = 0f;           // mulai dari 0 di setiap map
    private bool berjalan = true;

    static string Kunci(string level)
    {
        return "WaktuTerbaik_" + level;
    }

    // -1 kalau map ini belum pernah diselesaikan
    public static int AmbilTerbaik(string level)
    {
        return PlayerPrefs.GetInt(Kunci(level), -1);
    }

    // Dipanggil kalau map selesai tapi tidak ada timer di scene
    public static void TanpaWaktu()
    {
        waktuAkhir = 0;
        waktuTerbaik = 0;
        rekorBaru = false;
    }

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

        // Rekor waktu tercepat per map (per karakter karena nama scene berbeda)
        int lama = AmbilTerbaik(levelSelesai);
        rekorBaru = (lama < 0 || waktuAkhir < lama);
        if (rekorBaru)
        {
            PlayerPrefs.SetInt(Kunci(levelSelesai), waktuAkhir);
            PlayerPrefs.Save();
            waktuTerbaik = waktuAkhir;
        }
        else
        {
            waktuTerbaik = lama;
        }
    }
}