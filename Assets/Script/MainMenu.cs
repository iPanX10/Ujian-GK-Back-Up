using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Tombol Pilih Karakter")]
    [Tooltip("Centang agar tombol dan panel pilih karakter dibuat otomatis lewat script")]
    public bool buatTombolOtomatis = true;

    GameObject panel;
    Text teksTombolBuka;
    Text teksTerpilih;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (buatTombolOtomatis) BuatUIPilihKarakter();
        PerbaruiTeks();
    }

    // Tombol Play -> map 1 sesuai karakter yang dipilih
    public void StartGame()
    {
        SceneManager.LoadScene(PilihKarakter.NamaScene(1));
    }

    public void LevelSelect()
    {
        SceneManager.LoadScene("LevelMenu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    // ---------- Pilih karakter ----------
    // Dibuat public supaya bisa juga dipasang manual di OnClick tombol lewat Inspector
    public void BukaPilihKarakter()  { if (panel != null) panel.SetActive(true); }
    public void TutupPilihKarakter() { if (panel != null) panel.SetActive(false); }
    public void PilihKarakter1()     { Pilih(1); }
    public void PilihKarakter2()     { Pilih(2); }

    void Pilih(int nomor)
    {
        PilihKarakter.Terpilih = nomor;
        PerbaruiTeks();
    }

    void PerbaruiTeks()
    {
        string teks = "Karakter " + PilihKarakter.Terpilih;
        if (teksTombolBuka != null) teksTombolBuka.text = "PILIH KARAKTER (" + teks + ")";
        if (teksTerpilih != null) teksTerpilih.text = "Dipilih: " + teks;
    }

    // ---------- UI otomatis ----------
    void BuatUIPilihKarakter()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject c = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = c.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        }
        Transform induk = canvas.transform;

        // Tombol pembuka di pojok kiri bawah
        BuatTombol(induk, "TombolPilihKarakter", "PILIH KARAKTER",
            new Vector2(0f, 0f), new Vector2(20f, 20f), new Vector2(340f, 60f), BukaPilihKarakter, out teksTombolBuka);

        // Panel di tengah layar
        panel = new GameObject("PanelPilihKarakter", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(induk, false);
        RectTransform rp = panel.GetComponent<RectTransform>();
        rp.anchorMin = rp.anchorMax = rp.pivot = new Vector2(0.5f, 0.5f);
        rp.sizeDelta = new Vector2(460f, 380f);
        panel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.85f);

        Text judul;
        BuatLabel(panel.transform, "PILIH KARAKTER", new Vector2(0f, 150f), 34, out judul);
        BuatLabel(panel.transform, "", new Vector2(0f, 95f), 26, out teksTerpilih);

        Text dummy;
        BuatTombol(panel.transform, "Karakter1", "KARAKTER 1", new Vector2(0.5f, 0.5f), new Vector2(0f, 35f), new Vector2(300f, 60f), PilihKarakter1, out dummy);
        BuatTombol(panel.transform, "Karakter2", "KARAKTER 2", new Vector2(0.5f, 0.5f), new Vector2(0f, -40f), new Vector2(300f, 60f), PilihKarakter2, out dummy);
        BuatTombol(panel.transform, "Tutup", "OK", new Vector2(0.5f, 0.5f), new Vector2(0f, -130f), new Vector2(200f, 55f), TutupPilihKarakter, out dummy);

        panel.SetActive(false);
    }

    static Font CariFont()
    {
        return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    Button BuatTombol(Transform induk, string nama, string teks, Vector2 anchor, Vector2 posisi, Vector2 ukuran,
                      UnityAction aksi, out Text teksObjek)
    {
        GameObject go = new GameObject(nama, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(induk, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = (anchor.x == 0f) ? new Vector2(0f, 0f) : new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = posisi;
        rt.sizeDelta = ukuran;

        go.GetComponent<Image>().color = new Color(0.15f, 0.4f, 0.95f, 1f);
        Button b = go.GetComponent<Button>();
        b.onClick.AddListener(aksi);

        BuatLabel(go.transform, teks, Vector2.zero, 24, out teksObjek);
        RectTransform rl = teksObjek.GetComponent<RectTransform>();
        rl.anchorMin = Vector2.zero;
        rl.anchorMax = Vector2.one;
        rl.offsetMin = rl.offsetMax = Vector2.zero;
        return b;
    }

    void BuatLabel(Transform induk, string teks, Vector2 posisi, int ukuranFont, out Text hasil)
    {
        GameObject go = new GameObject("Teks", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(induk, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = posisi;
        rt.sizeDelta = new Vector2(420f, 50f);

        hasil = go.GetComponent<Text>();
        hasil.text = teks;
        hasil.font = CariFont();
        hasil.fontSize = ukuranFont;
        hasil.alignment = TextAnchor.MiddleCenter;
        hasil.color = Color.white;
        hasil.raycastTarget = false;
    }
}