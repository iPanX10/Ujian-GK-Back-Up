using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Suara dibuat lewat kode (tanpa file audio) dan terpasang otomatis di semua scene:
// musik menu, musik gameplay, efek klik tombol, lompat, terpental, dan menang.
public class AudioManager : MonoBehaviour
{
    const string KunciSuara = "SuaraNyala";
    const int Rate = 22050;
    const int Diam = -999;

    static AudioManager instance;

    AudioSource musik;
    AudioSource efek;
    AudioClip klik, lompat, menang, pantul, musikMenu, musikGame;
    readonly HashSet<int> sudahDipasang = new HashSet<int>();

    public static bool SuaraNyala
    {
        get { return PlayerPrefs.GetInt(KunciSuara, 1) == 1; }
        set
        {
            PlayerPrefs.SetInt(KunciSuara, value ? 1 : 0);
            PlayerPrefs.Save();
            if (instance != null) instance.Terapkan();
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Mulai()
    {
        if (instance != null) return;
        GameObject go = new GameObject("AudioManager");
        DontDestroyOnLoad(go);
        go.AddComponent<AudioManager>();
    }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        musik = gameObject.AddComponent<AudioSource>();
        musik.loop = true;
        musik.playOnAwake = false;
        musik.volume = 0.35f;

        efek = gameObject.AddComponent<AudioSource>();
        efek.playOnAwake = false;
        efek.volume = 1f;

        BuatSemuaSuara();
        Terapkan();

        SceneManager.sceneLoaded -= SaatSceneDimuat;
        SceneManager.sceneLoaded += SaatSceneDimuat;
    }

    void Start()
    {
        // Pengaman: kalau event sceneLoaded scene pertama terlewat
        SaatSceneDimuat(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= SaatSceneDimuat;
            instance = null;
        }
    }

    void SaatSceneDimuat(Scene scene, LoadSceneMode mode)
    {
        bool game = scene.name.StartsWith("GamePlay");
        AudioClip target = game ? musikGame : musikMenu;

        if (musik.clip != target)
        {
            musik.clip = target;
            musik.Play();
        }
        else if (!musik.isPlaying)
        {
            musik.Play();
        }

        // Semua tombol di scene ikut berbunyi saat diklik
        foreach (Button b in FindObjectsOfType<Button>(true)) PasangKlik(b);
    }

    void Terapkan()
    {
        bool mati = !SuaraNyala;
        musik.mute = mati;
        efek.mute = mati;
    }

    // ---------- Dipanggil dari script lain ----------
    public static void PasangKlik(Button b)
    {
        if (b == null || instance == null) return;
        if (!instance.sudahDipasang.Add(b.GetInstanceID())) return;
        b.onClick.AddListener(Klik);
    }

    public static void Klik()   { Mainkan(instance != null ? instance.klik : null, 0.8f); }
    public static void Lompat() { Mainkan(instance != null ? instance.lompat : null, 0.7f); }
    public static void Menang() { Mainkan(instance != null ? instance.menang : null, 1f); }
    public static void Pantul() { Mainkan(instance != null ? instance.pantul : null, 0.8f); }

    static void Mainkan(AudioClip c, float volume)
    {
        if (instance == null || c == null) return;
        instance.efek.PlayOneShot(c, volume);
    }

    // ---------- Pembuatan suara ----------
    void BuatSemuaSuara()
    {
        klik = BuatKlip("klik", 0.07f, t => Gel(900f, t) * Mathf.Exp(-t * 45f) * 0.6f);

        lompat = BuatKlip("lompat", 0.22f, t =>
            Mathf.Sin(2f * Mathf.PI * (320f * t + 1400f * t * t)) * (1f - t / 0.22f) * 0.5f);

        pantul = BuatKlip("pantul", 0.18f, t =>
            (Random.value * 2f - 1f) * Mathf.Exp(-t * 22f) * 0.6f + Gel(140f, t) * Mathf.Exp(-t * 18f) * 0.5f);

        int[] notaMenang = { 3, 7, 10, 15, 10, 15 };
        menang = BuatKlip("menang", 0.9f, t =>
        {
            int i = Mathf.Min((int)(t / 0.14f), notaMenang.Length - 1);
            float lokal = t - i * 0.14f;
            float f = Nada(notaMenang[i]);
            return (Kotak(f, t) * 0.2f + Gel(f, t) * 0.3f) * Mathf.Exp(-lokal * 5f);
        });

        // Musik menu: tenang
        musikMenu = BuatMusik("musikMenu", 90f,
            new int[] { 3, Diam, 7, Diam, 10, Diam, 7, Diam, 5, Diam, 3, Diam, 7, Diam, 5, Diam,
                        3, Diam, 7, Diam, 12, Diam, 10, Diam, 7, Diam, 5, Diam, 3, Diam, Diam, Diam },
            new int[] { -21, -24, -28, -26 });

        // Musik gameplay: lebih cepat dan bersemangat
        musikGame = BuatMusik("musikGame", 140f,
            new int[] { 0, 3, 7, 12, 7, 3, 0, 3, -2, 2, 5, 10, 5, 2, -2, 2,
                        -4, 0, 3, 8, 3, 0, -4, 0, -5, -2, 2, 7, 2, -2, -5, -2 },
            new int[] { -24, -26, -28, -29 });
    }

    AudioClip BuatKlip(string nama, float durasi, System.Func<float, float> fungsi)
    {
        int n = Mathf.CeilToInt(durasi * Rate);
        float[] data = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)Rate;
            float v = Mathf.Clamp(fungsi(t), -1f, 1f);
            float sisa = durasi - t;
            if (sisa < 0.01f) v *= sisa / 0.01f;      // fade di ujung supaya tidak "tek"
            data[i] = v;
        }
        AudioClip c = AudioClip.Create(nama, n, 1, Rate, false);
        c.SetData(data, 0);
        return c;
    }

    AudioClip BuatMusik(string nama, float bpm, int[] melodi, int[] bass)
    {
        float langkah = 60f / bpm / 2f;       // satu langkah = not 1/8
        int jumlah = melodi.Length;
        return BuatKlip(nama, langkah * jumlah, t =>
        {
            int i = Mathf.Min((int)(t / langkah), jumlah - 1);
            float lokal = t - i * langkah;
            float awal = Mathf.Clamp01(lokal * 300f);
            float s = 0f;

            if (melodi[i] != Diam)
                s += Kotak(Nada(melodi[i]), t) * 0.12f * Mathf.Exp(-lokal * 5f) * awal;

            if (i % 2 == 0)
                s += Segitiga(Nada(bass[(i / 8) % bass.Length]), t) * 0.25f * Mathf.Exp(-lokal * 2.5f) * awal;

            return s;
        });
    }

    static float Gel(float frek, float t)      { return Mathf.Sin(2f * Mathf.PI * frek * t); }
    static float Kotak(float frek, float t)    { return Mathf.Repeat(frek * t, 1f) < 0.5f ? 1f : -1f; }
    static float Segitiga(float frek, float t) { return 4f * Mathf.Abs(Mathf.Repeat(frek * t, 1f) - 0.5f) - 1f; }
    static float Nada(int semiton)             { return 440f * Mathf.Pow(2f, semiton / 12f); }
}