using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Pilih Karakter")]
    [Tooltip("Matikan kalau tidak mau tombol pilih karakter otomatis")]
    public bool buatTombolOtomatis = true;

    [Tooltip("Terisi otomatis di Editor (lalu simpan scene dengan Ctrl+S). Kalau kosong, seret prefab karakter ke sini.")]
    public GameObject prefabKarakter1;
    public GameObject prefabKarakter2;

    [Header("Opsional: pakai gambar PNG biasa sebagai pengganti preview 3D")]
    public Sprite gambarKarakter1;
    public Sprite gambarKarakter2;

    // indeks 1 dan 2 dipakai (0 diabaikan)
    readonly PreviewKarakter[] preview = new PreviewKarakter[3];
    readonly Outline[] garis = new Outline[3];
    readonly Image[] latarKartu = new Image[3];
    readonly Text[] namaKartu = new Text[3];

    GameObject panel;
    RawImage miniRaw;
    Image miniGambar;
    Text miniNama;

    static readonly Color Emas = new Color(1f, 0.82f, 0.2f, 1f);
    static readonly Color Biru = new Color(0.15f, 0.4f, 0.95f, 1f);
    static readonly Color KartuGelap = new Color(0.14f, 0.17f, 0.27f, 1f);
    static readonly Color KartuAktif = new Color(0.2f, 0.26f, 0.42f, 1f);

#if UNITY_EDITOR
    // Di Editor, prefab karakter diisi otomatis supaya tidak perlu drag manual
    void OnValidate()
    {
        bool berubah = false;
        if (prefabKarakter1 == null)
        {
            prefabKarakter1 = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Idle.prefab");
            berubah |= prefabKarakter1 != null;
        }
        if (prefabKarakter2 == null)
        {
            prefabKarakter2 = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/stumble idle (2).prefab");
            berubah |= prefabKarakter2 != null;
        }
        if (berubah) UnityEditor.EditorUtility.SetDirty(this);
    }
#endif

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;

        if (buatTombolOtomatis) BuatUI();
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
    // Public supaya bisa juga dipasang manual di OnClick tombol lewat Inspector
    public void BukaPilihKarakter()  { if (panel != null) panel.SetActive(true); }
    public void TutupPilihKarakter() { if (panel != null) panel.SetActive(false); }
    public void PilihKarakter1()     { Pilih(1); }
    public void PilihKarakter2()     { Pilih(2); }

    void Pilih(int nomor)
    {
        PilihKarakter.Terpilih = nomor;
        PerbaruiUI();
    }

    GameObject PrefabSlot(int slot) { return slot == 1 ? prefabKarakter1 : prefabKarakter2; }
    Sprite GambarSlot(int slot)     { return slot == 1 ? gambarKarakter1 : gambarKarakter2; }

    // ---------- UI otomatis ----------
    void BuatUI()
    {
        UIBantu.PastikanEventSystem();
        Canvas canvas = UIBantu.BuatCanvas("CanvasPilihKarakter", 50);
        Transform root = canvas.transform;

        for (int s = 1; s <= 2; s++)
        {
            if (GambarSlot(s) == null && PrefabSlot(s) != null)
                preview[s] = PreviewKarakter.Buat(PrefabSlot(s), s);
        }

        BuatKartuMini(root);
        BuatPanel(root);
        PerbaruiUI();
    }

    // Kartu kecil di pojok kiri bawah: gambar karakter terpilih, klik untuk mengganti
    void BuatKartuMini(Transform root)
    {
        Image kartu = UIBantu.Panel(root, "KartuKarakter", new Vector2(0.02f, 0.03f), new Vector2(0.17f, 0.34f),
            new Color(0f, 0f, 0f, 0.6f));

        Button b = kartu.gameObject.AddComponent<Button>();
        b.targetGraphic = kartu;
        b.onClick.AddListener(BukaPilihKarakter);
        AudioManager.PasangKlik(b);

        Outline o = kartu.gameObject.AddComponent<Outline>();
        o.effectColor = Emas;
        o.effectDistance = new Vector2(3f, -3f);

        Vector2 aMin = new Vector2(0.08f, 0.30f);
        Vector2 aMax = new Vector2(0.92f, 0.97f);

        RectTransform r1 = UIBantu.Kotak(kartu.transform, "Gambar3D", aMin, aMax);
        miniRaw = r1.gameObject.AddComponent<RawImage>();
        miniRaw.raycastTarget = false;

        RectTransform r2 = UIBantu.Kotak(kartu.transform, "GambarSprite", aMin, aMax);
        miniGambar = r2.gameObject.AddComponent<Image>();
        miniGambar.preserveAspect = true;
        miniGambar.raycastTarget = false;

        miniNama = UIBantu.Label(kartu.transform, "", new Vector2(0f, 0.15f), new Vector2(1f, 0.30f), 34, Color.white);
        UIBantu.Label(kartu.transform, "GANTI KARAKTER", new Vector2(0f, 0.02f), new Vector2(1f, 0.14f), 26, Emas);
    }

    // Layar pilihan: dua kartu karakter berdampingan
    void BuatPanel(Transform root)
    {
        // Latar gelap seluruh layar (juga menahan klik ke tombol menu di belakangnya)
        Image gelap = UIBantu.Panel(root, "PanelPilihKarakter", Vector2.zero, Vector2.one, new Color(0f, 0f, 0f, 0.75f));
        panel = gelap.gameObject;

        Image jendela = UIBantu.Panel(panel.transform, "Jendela", new Vector2(0.14f, 0.08f), new Vector2(0.86f, 0.92f),
            new Color(0.07f, 0.09f, 0.16f, 0.97f));

        UIBantu.Label(jendela.transform, "PILIH KARAKTER", new Vector2(0f, 0.86f), new Vector2(1f, 0.98f), 70, Color.white);

        BuatKartuPilihan(jendela.transform, 1, new Vector2(0.05f, 0.20f), new Vector2(0.48f, 0.84f));
        BuatKartuPilihan(jendela.transform, 2, new Vector2(0.52f, 0.20f), new Vector2(0.95f, 0.84f));

        UIBantu.Tombol(jendela.transform, "OK", new Vector2(0.38f, 0.04f), new Vector2(0.62f, 0.15f), TutupPilihKarakter, Biru);

        panel.SetActive(false);
    }

    void BuatKartuPilihan(Transform induk, int slot, Vector2 aMin, Vector2 aMax)
    {
        Image kartu = UIBantu.Panel(induk, "Kartu " + slot, aMin, aMax, KartuGelap);
        latarKartu[slot] = kartu;

        Button b = kartu.gameObject.AddComponent<Button>();
        b.targetGraphic = kartu;
        int nomor = slot;
        b.onClick.AddListener(() => Pilih(nomor));
        AudioManager.PasangKlik(b);

        Outline o = kartu.gameObject.AddComponent<Outline>();
        o.effectColor = Emas;
        o.effectDistance = new Vector2(6f, -6f);
        garis[slot] = o;

        RectTransform area = UIBantu.Kotak(kartu.transform, "Gambar", new Vector2(0.08f, 0.24f), new Vector2(0.92f, 0.97f));
        Sprite sp = GambarSlot(slot);
        if (sp != null)
        {
            Image im = area.gameObject.AddComponent<Image>();
            im.sprite = sp;
            im.preserveAspect = true;
            im.raycastTarget = false;
        }
        else
        {
            RawImage ri = area.gameObject.AddComponent<RawImage>();
            ri.raycastTarget = false;
            if (preview[slot] != null) ri.texture = preview[slot].hasil;
            else ri.color = new Color(0.3f, 0.3f, 0.3f, 1f);   // tidak ada gambar maupun prefab
        }

        namaKartu[slot] = UIBantu.Label(kartu.transform, "", new Vector2(0f, 0.02f), new Vector2(1f, 0.22f), 46, Color.white);
    }

    void PerbaruiUI()
    {
        int dipilih = PilihKarakter.Terpilih;

        for (int s = 1; s <= 2; s++)
        {
            bool aktif = (s == dipilih);
            if (garis[s] != null) garis[s].enabled = aktif;
            if (latarKartu[s] != null) latarKartu[s].color = aktif ? KartuAktif : KartuGelap;
            if (namaKartu[s] != null)
            {
                namaKartu[s].text = aktif ? PilihKarakter.Nama(s) + " - DIPILIH" : PilihKarakter.Nama(s);
                namaKartu[s].color = aktif ? Emas : Color.white;
            }
        }

        if (miniNama != null) miniNama.text = PilihKarakter.Nama(dipilih);

        Sprite sp = GambarSlot(dipilih);
        if (miniGambar != null)
        {
            miniGambar.sprite = sp;
            miniGambar.enabled = sp != null;
        }
        if (miniRaw != null)
        {
            miniRaw.enabled = sp == null;
            if (preview[dipilih] != null)
            {
                miniRaw.texture = preview[dipilih].hasil;
                miniRaw.color = Color.white;
            }
            else
            {
                miniRaw.texture = null;
                miniRaw.color = new Color(0.3f, 0.3f, 0.3f, 1f);
            }
        }
    }
}