using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;

// Alat bantu membuat UI lewat kode (dipakai MainMenu dan PauseMenu).
// Ukuran memakai anchor (pecahan layar), jadi tampilan menyesuaikan resolusi.
public static class UIBantu
{
    public static Font CariFont()
    {
        return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    public static Canvas BuatCanvas(string nama, int urutan)
    {
        GameObject go = new GameObject(nama, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas c = go.GetComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = urutan;

        CanvasScaler cs = go.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920f, 1080f);
        cs.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        cs.matchWidthOrHeight = 0.5f;
        return c;
    }

    // Tombol tidak bisa diklik kalau tidak ada EventSystem di scene
    public static void PastikanEventSystem()
    {
        if (UnityEngine.Object.FindObjectOfType<EventSystem>() != null) return;
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    public static RectTransform Kotak(Transform induk, string nama, Vector2 aMin, Vector2 aMax)
    {
        GameObject go = new GameObject(nama, typeof(RectTransform));
        go.transform.SetParent(induk, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = aMin;
        rt.anchorMax = aMax;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return rt;
    }

    public static Image Panel(Transform induk, string nama, Vector2 aMin, Vector2 aMax, Color warna)
    {
        RectTransform rt = Kotak(induk, nama, aMin, aMax);
        Image img = rt.gameObject.AddComponent<Image>();
        img.color = warna;
        return img;
    }

    public static Text Label(Transform induk, string teks, Vector2 aMin, Vector2 aMax, int ukuranMaks, Color warna)
    {
        RectTransform rt = Kotak(induk, "Teks", aMin, aMax);
        Text t = rt.gameObject.AddComponent<Text>();
        t.text = teks;
        t.font = CariFont();
        t.fontSize = ukuranMaks;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = warna;
        t.resizeTextForBestFit = true;      // teks mengecil otomatis kalau kotaknya sempit
        t.resizeTextMinSize = 10;
        t.resizeTextMaxSize = ukuranMaks;
        t.raycastTarget = false;
        return t;
    }

    public static Button Tombol(Transform induk, string teks, Vector2 aMin, Vector2 aMax, UnityAction aksi, Color warna)
    {
        Image img = Panel(induk, "Tombol " + teks, aMin, aMax, warna);
        Button b = img.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        b.onClick.AddListener(aksi);
        Label(img.transform, teks, new Vector2(0.05f, 0.1f), new Vector2(0.95f, 0.9f), 48, Color.white);
        AudioManager.PasangKlik(b);
        return b;
    }

    public static Slider BuatSlider(Transform induk, string nama, Vector2 aMin, Vector2 aMax, float nilaiAwal, UnityAction<float> aksi)
    {
        Image bg = Panel(induk, "Slider " + nama, aMin, aMax, new Color(0.2f, 0.2f, 0.2f, 0.9f));
        Slider s = bg.gameObject.AddComponent<Slider>();

        Image fillArea = Panel(bg.transform, "Fill Area", Vector2.zero, Vector2.one, Color.clear);
        Image fill = Panel(fillArea.transform, "Fill", Vector2.zero, Vector2.one, new Color(0.2f, 0.7f, 1f, 1f));
        s.fillRect = fill.rectTransform;

        s.minValue = 0f;
        s.maxValue = 1f;
        s.value = nilaiAwal;
        s.onValueChanged.AddListener(aksi);
        return s;
    }
}