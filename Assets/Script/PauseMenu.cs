using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Menu jeda (tekan ESC). Terpasang otomatis di semua scene yang namanya diawali "GamePlay",
// jadi tidak perlu mengubah scene.
public class PauseMenu : MonoBehaviour
{
    GameObject panel;
    Text teksSuara;
    bool jeda;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Daftar()
    {
        SceneManager.sceneLoaded -= SaatSceneDimuat;
        SceneManager.sceneLoaded += SaatSceneDimuat;
    }

    static void SaatSceneDimuat(Scene scene, LoadSceneMode mode)
    {
        Time.timeScale = 1f;
        if (scene.name.StartsWith("GamePlay") && FindObjectOfType<PauseMenu>() == null)
            new GameObject("PauseMenu").AddComponent<PauseMenu>();
    }

    void Start()
    {
        BuatUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (jeda) Lanjut();
            else Jeda();
        }
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }

    void Jeda()
    {
        jeda = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        panel.SetActive(true);
    }

    public void Lanjut()
    {
        jeda = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        panel.SetActive(false);
    }

    void Ulangi()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void KeMenuUtama()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    void UbahSuara()
    {
        AudioManager.SuaraNyala = !AudioManager.SuaraNyala;
        PerbaruiTeksSuara();
    }

    void PerbaruiTeksSuara()
    {
        if (teksSuara != null) teksSuara.text = "SUARA: " + (AudioManager.SuaraNyala ? "ON" : "OFF");
    }

    void BuatUI()
    {
        UIBantu.PastikanEventSystem();
        Canvas canvas = UIBantu.BuatCanvas("CanvasJeda", 100);
        canvas.transform.SetParent(transform, false);

        // Petunjuk kecil di pojok kanan bawah
        UIBantu.Label(canvas.transform, "ESC = Jeda", new Vector2(0.80f, 0.01f), new Vector2(0.99f, 0.05f),
            28, new Color(1f, 1f, 1f, 0.6f));

        Image gelap = UIBantu.Panel(canvas.transform, "PanelJeda", Vector2.zero, Vector2.one, new Color(0f, 0f, 0f, 0.7f));
        panel = gelap.gameObject;

        Image jendela = UIBantu.Panel(panel.transform, "Jendela", new Vector2(0.32f, 0.18f), new Vector2(0.68f, 0.82f),
            new Color(0.07f, 0.09f, 0.16f, 0.97f));
        Color biru = new Color(0.15f, 0.4f, 0.95f, 1f);

        UIBantu.Label(jendela.transform, "JEDA", new Vector2(0f, 0.84f), new Vector2(1f, 0.97f), 72, Color.white);
        UIBantu.Tombol(jendela.transform, "LANJUT",    new Vector2(0.12f, 0.64f), new Vector2(0.88f, 0.78f), Lanjut, biru);
        UIBantu.Tombol(jendela.transform, "ULANGI MAP", new Vector2(0.12f, 0.47f), new Vector2(0.88f, 0.61f), Ulangi, biru);
        Button suara = UIBantu.Tombol(jendela.transform, "SUARA", new Vector2(0.12f, 0.30f), new Vector2(0.88f, 0.44f), UbahSuara, biru);
        UIBantu.Tombol(jendela.transform, "MENU UTAMA", new Vector2(0.12f, 0.13f), new Vector2(0.88f, 0.27f), KeMenuUtama,
            new Color(0.8f, 0.25f, 0.25f, 1f));

        teksSuara = suara.GetComponentInChildren<Text>(true);
        PerbaruiTeksSuara();

        panel.SetActive(false);
    }
}