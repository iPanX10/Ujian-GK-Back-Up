using UnityEngine;

// Pasang di parent "Rintangan putar". Semua anaknya berputar mengelilingi titik tengah lingkaran mereka sendiri.
public class RintanganPutar : MonoBehaviour
{
    public float kecepatanPutar = -20f;   // derajat per detik, ganti tanda minus untuk balik arah

    Rigidbody[] badan;
    Vector3[] posisiAwal;
    Quaternion[] rotasiAwal;
    Vector3 pusat;
    float sudut;

    void Awake()
    {
        int jumlah = transform.childCount;
        badan = new Rigidbody[jumlah];
        posisiAwal = new Vector3[jumlah];
        rotasiAwal = new Quaternion[jumlah];
        pusat = Vector3.zero;

        for (int i = 0; i < jumlah; i++)
        {
            GameObject anak = transform.GetChild(i).gameObject;
            anak.tag = "Rintangan";

            // Titik tengah lingkaran = rata-rata posisi semua rintangan
            pusat += anak.GetComponent<Renderer>().bounds.center / jumlah;
            posisiAwal[i] = anak.transform.position;
            rotasiAwal[i] = anak.transform.rotation;

            Rigidbody rb = anak.GetComponent<Rigidbody>();
            if (rb == null) rb = anak.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            badan[i] = rb;
        }
    }

    void FixedUpdate()
    {
        sudut += kecepatanPutar * Time.fixedDeltaTime;
        Quaternion putar = Quaternion.AngleAxis(sudut, Vector3.up);

        for (int i = 0; i < badan.Length; i++)
        {
            badan[i].MovePosition(pusat + putar * (posisiAwal[i] - pusat));
            badan[i].MoveRotation(putar * rotasiAwal[i]);
        }
    }
}