using UnityEngine;

// Menampilkan model 3D karakter (berputar pelan) ke sebuah RenderTexture,
// supaya bisa dipakai sebagai "gambar karakter" di UI (RawImage).
// Model ditaruh jauh dari scene dan hanya dilihat kamera preview (layer 31).
public class PreviewKarakter : MonoBehaviour
{
    const int LayerPreview = 31;

    public RenderTexture hasil;
    public float kecepatanPutar = 35f;   // derajat per detik

    GameObject poros;

    public static PreviewKarakter Buat(GameObject prefab, int slot)
    {
        if (prefab == null) return null;

        GameObject go = new GameObject("PreviewKarakter " + slot);
        go.transform.position = new Vector3(5000f + slot * 100f, 5000f, 5000f);
        PreviewKarakter p = go.AddComponent<PreviewKarakter>();
        p.Siapkan(prefab);
        return p;
    }

    void Siapkan(GameObject prefab)
    {
        hasil = new RenderTexture(512, 512, 24, RenderTextureFormat.ARGB32);
        hasil.name = "PreviewKarakterTexture";

        // Model: semua script dimatikan supaya tidak jalan di menu (mis. script gerak yang butuh kamera)
        GameObject model = Instantiate(prefab, transform.position, Quaternion.identity);
        foreach (MonoBehaviour mb in model.GetComponentsInChildren<MonoBehaviour>(true)) mb.enabled = false;
        foreach (Rigidbody rb in model.GetComponentsInChildren<Rigidbody>(true)) { rb.isKinematic = true; rb.useGravity = false; }
        foreach (Collider c in model.GetComponentsInChildren<Collider>(true)) c.enabled = false;
        foreach (Animator a in model.GetComponentsInChildren<Animator>(true)) a.applyRootMotion = false;
        foreach (Transform t in model.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = LayerPreview;

        Bounds b = HitungBounds(model);

        // Poros putar di tengah badan karakter, supaya berputar di tempat
        poros = new GameObject("Poros");
        poros.transform.SetParent(transform, true);
        poros.transform.position = new Vector3(b.center.x, b.min.y, b.center.z);
        model.transform.SetParent(poros.transform, true);

        // Kamera ortografik menghadap bagian depan karakter
        GameObject kg = new GameObject("KameraPreview");
        kg.transform.SetParent(transform, true);
        Camera kamera = kg.AddComponent<Camera>();
        kamera.clearFlags = CameraClearFlags.SolidColor;
        kamera.backgroundColor = new Color(0f, 0f, 0f, 0f);
        kamera.cullingMask = 1 << LayerPreview;
        kamera.orthographic = true;
        kamera.orthographicSize = Mathf.Max(b.extents.y, Mathf.Max(b.extents.x, b.extents.z)) * 1.15f;
        kamera.nearClipPlane = 0.1f;
        kamera.farClipPlane = 50f;
        kamera.depth = -20f;
        kamera.allowHDR = false;
        kamera.allowMSAA = false;
        kamera.targetTexture = hasil;
        kg.transform.position = b.center + new Vector3(0f, 0f, 20f);
        kg.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

        // Lampu khusus preview (hanya mengenai layer preview)
        GameObject lg = new GameObject("CahayaPreview");
        lg.transform.SetParent(transform, true);
        Light cahaya = lg.AddComponent<Light>();
        cahaya.type = LightType.Directional;
        cahaya.cullingMask = 1 << LayerPreview;
        cahaya.intensity = 0.9f;
        cahaya.color = Color.white;
        lg.transform.rotation = Quaternion.Euler(25f, 160f, 0f);
    }

    static Bounds HitungBounds(GameObject g)
    {
        Renderer[] rs = g.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return new Bounds(g.transform.position + Vector3.up, Vector3.one * 2f);

        Bounds b = rs[0].bounds;
        for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
        return b;
    }

    void Update()
    {
        if (poros != null)
            poros.transform.Rotate(0f, kecepatanPutar * Time.unscaledDeltaTime, 0f, Space.World);
    }

    void OnDestroy()
    {
        if (hasil != null)
        {
            hasil.Release();
            Destroy(hasil);
        }
    }
}