using UnityEngine;

// Pasang di parent "Rintangan kiri kanan".
// Tiap anak mulai dari posisi yang diatur di scene, lalu geser ke sisi seberang dan balik lagi.
public class RintanganGeser : MonoBehaviour
{
    public float pusatLintasanZ = 0f;   // garis tengah lintasan
    public float kecepatanGeser = 4f;   // kecepatan tertinggi (unit per detik)
    public float jarakTengah = 3f;      // jarak geser untuk rintangan yang ditaruh pas di tengah

    Rigidbody[] badan;
    Vector3[] posisiAwal;
    float[] jarak;
    float[] fase;

    void Awake()
    {
        int jumlah = transform.childCount;
        badan = new Rigidbody[jumlah];
        posisiAwal = new Vector3[jumlah];
        jarak = new float[jumlah];
        fase = new float[jumlah];

        for (int i = 0; i < jumlah; i++)
        {
            GameObject anak = transform.GetChild(i).gameObject;
            anak.tag = "Rintangan";

            Rigidbody rb = anak.GetComponent<Rigidbody>();
            if (rb == null) rb = anak.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;

            badan[i] = rb;
            posisiAwal[i] = anak.transform.position;

            // Selisih dari tengah menentukan sisi mulai (kiri/kanan) dan sejauh apa gesernya
            float selisih = posisiAwal[i].z - pusatLintasanZ;
            jarak[i] = Mathf.Abs(selisih) < 0.5f ? jarakTengah : Mathf.Abs(selisih);
            fase[i] = Mathf.Acos(Mathf.Clamp(selisih / jarak[i], -1f, 1f));
        }
    }

    void FixedUpdate()
    {
        for (int i = 0; i < badan.Length; i++)
        {
            float sudut = Time.timeSinceLevelLoad * kecepatanGeser / jarak[i] + fase[i];
            Vector3 posisi = posisiAwal[i];
            posisi.z = pusatLintasanZ + Mathf.Cos(sudut) * jarak[i];
            badan[i].MovePosition(posisi);
        }
    }
}