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

    void Pantulkan(Collision collision)
    {
        if (collision.gameObject.GetComponent<CharacterMovement>() == null) return;

        // Hanya memantul kalau diinjak dari atas, bukan ditabrak dari samping
        if (collision.transform.position.y < GetComponent<Collider>().bounds.center.y) return;

        Rigidbody rb = collision.rigidbody;
        rb.velocity = new Vector3(rb.velocity.x, induk.kecepatanPantul, rb.velocity.z);
    }
}