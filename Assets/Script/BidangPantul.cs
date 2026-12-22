using UnityEngine;

// Ditambahkan otomatis oleh Trampolin.cs, tidak perlu dipasang manual
public class BidangPantul : MonoBehaviour
{
    [HideInInspector] public Trampolin induk;

    void OnCollisionEnter(Collision collision)
    {
        Pantulkan(collision);
    }

    void OnCollisionStay(Collision collision)
    {
        Pantulkan(collision);
    }

    // Dianggap karakter kalau punya salah satu script gerak karakter.
    // Dicek lewat nama teks, jadi tidak error walau salah satu script tidak ada di project.
    bool AdalahKarakter(GameObject obj)
    {
        return obj.GetComponent("CharacterMovementChar2") != null;
    }
    void Pantulkan(Collision collision)
    {
        if (!AdalahKarakter(collision.gameObject)) return;
        // Hanya memantul kalau diinjak dari atas, bukan ditabrak dari samping
        if (collision.transform.position.y < GetComponent<Collider>().bounds.center.y) return;

        Rigidbody rb = collision.rigidbody;
        if (rb == null) return;
        rb.velocity = new Vector3(rb.velocity.x, induk.kecepatanPantul, rb.velocity.z);
    }
}