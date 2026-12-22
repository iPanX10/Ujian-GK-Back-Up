using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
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
    public string sceneMainMenu = "MainMenu";

    void Start()
    {
        // Di scene ScoreMenu 2 dan 3 script ini terpasang DUA kali di objek yang sama.
        // Sisakan satu saja supaya tombol tidak dipanggil berkali-kali.
        ScoreMenu[] semua = GetComponents<ScoreMenu>();
        if (semua.Length > 1 && semua[0] != this)
        {
            Destroy(this);
            return;
        }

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
        TampilkanTerbaik();

        PasangAksi(tombolNext, NextMap);
        PasangAksi(tombolLevel, KeMenuLevel);
        PasangAksi(tombolRetry, UlangiMap);
    }

    // Tombol yang sudah diisi OnClick di Inspector tidak dipasang lagi lewat script (biar tidak ganda)
    void PasangAksi(Button b, UnityAction aksi)
    {
        if (b == null) return;
        if (b.onClick.GetPersistentEventCount() > 0) return;
        b.onClick.AddListener(aksi);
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
    [Header("Teks tambahan di bawah skor")]
    public float jarakTeksTerbaik = -90f;   // jarak tiap baris ke bawah dari teks skor (atur kalau menimpa tombol)

    // Menampilkan baris "REKOR BARU!/Terbaik" dan "Jatuh: N kali" di bawah teks skor
    void TampilkanTerbaik()
    {
        int baris = 1;

        if (TimeScore.waktuTerbaik > 0)
        {
            string teks = TimeScore.rekorBaru ? "REKOR BARU!" : "Terbaik: " + TimeScore.waktuTerbaik;
            TambahBaris(teks, baris);
            baris++;
        }

        TambahBaris("<color=red>Jatuh: " + TimeScore.jumlahJatuh + " kali</color>", baris);
    }

    // Menyalin teks skor (supaya gayanya sama), lalu mengganti isi dan posisinya
    void TambahBaris(string teks, int urutan)
    {
        if (objekScore == null) return;

        GameObject salin = Instantiate(objekScore, objekScore.transform.parent);
        foreach (ScoreDisplay sd in salin.GetComponents<ScoreDisplay>()) sd.enabled = false;

        RectTransform rt = salin.GetComponent<RectTransform>();
        if (rt != null) rt.anchoredPosition += new Vector2(0f, jarakTeksTerbaik * urutan);

        Text t = salin.GetComponent<Text>();
        if (t != null)
        {
            t.text = teks;
            t.fontSize = Mathf.RoundToInt(t.fontSize * 0.6f);
        }

        TMP_Text tmp = salin.GetComponent<TMP_Text>();
        if (tmp != null)
        {
            tmp.text = teks;
            tmp.fontSize = tmp.fontSize * 0.6f;
        }
    }

    public void NextMap()
    {
        // Urutan map: 1 -> 2 -> 3 -> MainMenu, scene-nya mengikuti karakter yang dipilih
        string berikutnya;
        switch (TimeScore.levelSelesai)
        {
            case "GamePlay":
            case "GamePlay Char2":
                berikutnya = PilihKarakter.NamaScene(2); break;
            case "GamePlay2":
            case "GamePlay 2 Char2":
                berikutnya = PilihKarakter.NamaScene(3); break;
            default:
                berikutnya = sceneMainMenu; break;   // map terakhir
        }
        SceneManager.LoadScene(berikutnya);
    }

    // Tombol level -> ke menu level
    public void KeMenuLevel()
    {
        SceneManager.LoadScene(sceneMenuLevel);
    }

    // Nama ini dipakai OnClick tombol "go menu level" di scene (sebelumnya method-nya tidak ada)
    public void LevelSelect()
    {
        KeMenuLevel();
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