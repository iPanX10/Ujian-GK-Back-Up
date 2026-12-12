using UnityEngine;

// Pasang di parent "Trampolin": semua anaknya memantulkan karakter ke atas
public class Trampolin : MonoBehaviour
{
    public float kecepatanPantul = 11f; // makin besar makin tinggi

    void Awake()
    {
        foreach (Collider c in GetComponentsInChildren<Collider>())
        {
            if (c.gameObject != gameObject)
                c.gameObject.AddComponent<BidangPantul>().induk = this;
        }
    }
}