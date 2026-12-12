using System.Collections.Generic;
using UnityEngine;

// Pasang di "arena3". Objek dicari otomatis dari namanya, jadi tidak perlu diseret satu-satu.
//   baling...               -> berputar
//   Cube.002 - Cube.010     -> diam, bikin mantul
//   Cube.012                -> geser kiri kanan
//   RINTANGAN KIRI KANAN... -> geser kiri kanan (kecuali 3.xxx di start dan finish)
public class RintanganMap3 : MonoBehaviour
{
    public float kecepatanBaling = 80f;      // baling, derajat per detik
    public float kecepatanBaling001 = -130f; // baling.001, minus = arah kebalikan
    public float kecepatanGeser = 4f;     // unit per detik
    public float jarakTengah = 3f;        // jarak geser untuk rintangan yang ditaruh pas di tengah
    public bool tukarSumbu = false;       // centang kalau rintangan malah geser maju mundur

    class Gerak
    {
        public Rigidbody badan;
        public bool baling;
        public Vector3 posisiAwal, pusat, sumbu;
        public Quaternion rotasiAwal;
        public float jarak, fase, selisih, kecepatan;
    }

    readonly List<Gerak> daftar = new List<Gerak>();
    float waktu;

    void Awake()
    {
        Renderer[] semua = GetComponentsInChildren<Renderer>();
        if (semua.Length == 0) return;

        // Arah lintasan = sisi arena yang paling panjang, kiri kanan = sisi satunya
        Bounds arena = semua[0].bounds;
        foreach (Renderer r in semua) arena.Encapsulate(r.bounds);
        bool majuDiX = arena.size.x > arena.size.z;
        if (tukarSumbu) majuDiX = !majuDiX;
        Vector3 samping = majuDiX ? Vector3.forward : Vector3.right;

        foreach (Renderer r in semua)
        {
            // Cube.002 sampai Cube.010 (termasuk salinannya): diam, tapi bikin karakter mantul
            int nomor;
            if (r.name.StartsWith("Cube.") && r.name.Length >= 8 &&
                int.TryParse(r.name.Substring(5, 3), out nomor) && nomor >= 2 && nomor <= 10)
            {
                r.gameObject.tag = "Rintangan";
                continue;
            }

            bool baling = r.name.StartsWith("baling");
            bool cubeGeser = r.name == "Cube.012";
            if (!baling && !cubeGeser && !r.name.StartsWith("RINTANGAN KIRI KANAN")) continue;
            // 3.xxx = hiasan di garis start dan finish, dibiarkan diam
            if (r.name.StartsWith("RINTANGAN KIRI KANAN 3")) continue;

            Gerak g = new Gerak();
            g.baling = baling;
            g.posisiAwal = r.transform.position;
            g.rotasiAwal = r.transform.rotation;
            g.pusat = r.bounds.center;

            if (baling)
            {
                g.kecepatan = r.name == "baling.001" ? kecepatanBaling001 : kecepatanBaling;

                // Poros putar = sisi baling-baling yang paling tipis
                Vector3 s = r.bounds.size;
                if (s.x <= s.y && s.x <= s.z) g.sumbu = Vector3.right;
                else if (s.z <= s.y) g.sumbu = Vector3.forward;
                else g.sumbu = Vector3.up;
            }
            else
            {
                g.sumbu = samping;
                g.selisih = Vector3.Dot(r.bounds.center - arena.center, samping);
                g.jarak = Mathf.Abs(g.selisih) < 0.5f ? jarakTengah : Mathf.Abs(g.selisih);
                g.fase = Mathf.Acos(Mathf.Clamp(g.selisih / g.jarak, -1f, 1f));
            }

            if (!cubeGeser) r.gameObject.tag = "Rintangan";   // Cube.012 cuma geser, tidak bikin mantul
            Rigidbody rb = r.GetComponent<Rigidbody>();
            if (rb == null) rb = r.gameObject.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            g.badan = rb;
            daftar.Add(g);
        }
    }

    void FixedUpdate()
    {
        waktu += Time.fixedDeltaTime;

        foreach (Gerak g in daftar)
        {
            if (g.baling)
            {
                Quaternion putar = Quaternion.AngleAxis(g.kecepatan * waktu, g.sumbu);
                g.badan.MovePosition(g.pusat + putar * (g.posisiAwal - g.pusat));
                g.badan.MoveRotation(putar * g.rotasiAwal);
            }
            else
            {
                float geser = Mathf.Cos(waktu * kecepatanGeser / g.jarak + g.fase) * g.jarak;
                g.badan.MovePosition(g.posisiAwal + g.sumbu * (geser - g.selisih));
            }
        }
    }
}