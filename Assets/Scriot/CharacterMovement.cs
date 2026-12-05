using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CharacterMovement : MonoBehaviour
{
    Rigidbody rb;
    Animator animator;
    public Camera playerCamera; // Referensi ke kamera pemain
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public float rotationSpeed = 10f; // Kecepatan rotasi karakter
    public float knockbackForce = 1000f; // Kekuatan pantulan (sesuaikan jika Mass = 20)
    private bool isGrounded = true;
    private float knockbackTimer = 0f; // Jeda kontrol saat terpental

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
    }

    void FixedUpdate()
    {
        // Jika sedang terpental, tahan kontrol gerak sementara agar efek pantulan terasa
        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.fixedDeltaTime;
            return;
        }

        // Ambil input
        float moveX = Input.GetAxisRaw("Horizontal"); // A/D
        float moveZ = Input.GetAxisRaw("Vertical"); // W/S

        // Arah maju & kanan relatif terhadap kamera (abaikan rotasi Y kamera saja)
        Vector3 forward = playerCamera.transform.forward;
        Vector3 right = playerCamera.transform.right;

        // Nol-kan komponen Y agar tidak miring saat kamera melihat ke atas/bawah
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        // Hitung arah gerak di bidang horizontal (XZ)
        Vector3 moveDirection = forward * moveZ + right * moveX;
        moveDirection = moveDirection.normalized;

        // Terapkan kecepatan horizontal
        Vector3 targetVelocity = new Vector3(
            moveDirection.x * moveSpeed,
            rb.velocity.y, // Pertahankan kecepatan vertikal (gravitasi/lompat)
            moveDirection.z * moveSpeed
        );
        rb.velocity = targetVelocity;

        // Rotasi karakter menghadap arah gerak (hanya jika bergerak)
        if (moveDirection.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));
        }

        // Lompat
        if (Input.GetKey(KeyCode.Space) && isGrounded)
        {
            rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            if (animator != null) animator.SetTrigger("jumpTrigger");
            isGrounded = false;
        }

        bool isMoving = moveX != 0 || moveZ != 0;
        if (animator != null) animator.SetBool("isMoving", isMoving);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
        // Pantulan jika rintangan pakai Collider padat (Is Trigger mati)
        else if (collision.gameObject.CompareTag("Rintangan"))
        {
            Terpental(collision.contacts[0].point);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Crown"))
        {
            Destroy(other.gameObject);
            SceneManager.LoadScene("MainMenu");
        }
        // Pantulan jika rintangan pakai Is Trigger aktif (seperti bilah baling-baling)
        else if (other.gameObject.CompareTag("Rintangan"))
        {
            Terpental(other.ClosestPoint(transform.position));
        }
    }

    void Terpental(Vector3 titikBenturan)
    {
        // Arah dorongan menjauh dari titik bilah yang menyentuh karakter
        Vector3 arahPantul = (transform.position - titikBenturan).normalized;
        arahPantul.y = 0.4f; // Sedikit ke atas supaya tidak tersangkut lantai

        rb.velocity = Vector3.zero;
        rb.AddForce(arahPantul.normalized * knockbackForce, ForceMode.Impulse);

        knockbackTimer = 0.25f; // Tahan tombol gerak selama 0.25 detik
        isGrounded = false;
    }
}