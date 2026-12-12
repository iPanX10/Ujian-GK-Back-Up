using UnityEngine;

// Pasang di parent "puteran": tiap anak berputar di titik tengah bentuknya sendiri
// (pivot dari Blender menumpuk di satu titik, jadi tidak bisa pakai pivot bawaan)
public class PiringanPutar : MonoBehaviour
{
    public Vector3 arahPutar = new Vector3(0, 1, 0);
    public float kecepatanPutar = 60f;    // derajat per detik
    public bool selangSeling = true;      // arah putar piringan bergantian
    public bool jadikanRintangan = false; // centang kalau mau karakter terpental saat kena

    Rigidbody[] badan;
    Vector3[] pusat;

    void Awake()
    {
        badan = new Rigidbody[transform.childCount];
        pusat = new Vector3[transform.childCount];

        for (int i = 0; i < badan.Length; i++)
        {
            GameObject anak = transform.GetChild(i).gameObject;
            if (jadikanRintangan) anak.tag = "Rintangan";

            Renderer r = anak.GetComponent<Renderer>();
            pusat[i] = r != null ? r.bounds.center : anak.transform.position;

            Rigidbody rb = anak.GetComponent<Rigidbody>();
            if (rb == null) rb = anak.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            badan[i] = rb;
        }
    }

    // Seberapa cepat titik di atas sebuah cincin terbawa putaran (dipakai karakter)
    public Vector3 KecepatanDiTitik(Rigidbody cincin, Vector3 titik)
    {
        int i = System.Array.IndexOf(badan, cincin);
        if (i < 0) return Vector3.zero;

        float arah = (selangSeling && i % 2 == 1) ? -1f : 1f;
        Quaternion putar = Quaternion.AngleAxis(arah * kecepatanPutar * Time.fixedDeltaTime, arahPutar.normalized);
        Vector3 dari = titik - pusat[i];
        return (putar * dari - dari) / Time.fixedDeltaTime;
    }

    void FixedUpdate()
    {
        for (int i = 0; i < badan.Length; i++)
        {
            float arah = (selangSeling && i % 2 == 1) ? -1f : 1f;
            Quaternion putar = Quaternion.AngleAxis(arah * kecepatanPutar * Time.fixedDeltaTime, arahPutar.normalized);

            badan[i].MovePosition(pusat[i] + putar * (badan[i].position - pusat[i]));
            badan[i].MoveRotation(putar * badan[i].rotation);
        }
    }
}