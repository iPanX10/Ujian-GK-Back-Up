using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // [Tambahan] dibutuhkan SceneManager

public class CharacterMovement : MonoBehaviour
{
    Rigidbody rb;
    Animator animator;
    public Camera playerCamera; // Referensi ke kamera pemain
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public float rotationSpeed = 10f; // Kecepatan rotasi karakter
    private bool isGrounded = true;
    public Text scoreText;
    private float score = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        scoreText.text = "Score: " + score;
    }

    void FixedUpdate()
    {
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
            if (animator != null) animator.SetTrigger("jumpTrigger"); // [Tambahan] cek null
            isGrounded = false;
        }

        bool isMoving = moveX != 0 || moveZ != 0;
        if (animator != null) animator.SetBool("isMoving", isMoving); // [Tambahan] cek null

        // Kembali ke MainMenu setelah semua koin terkumpul (17 = jumlah koin di scene)
        if (score == 17)
        {
            SceneManager.LoadScene("MainMenu");
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnTriggerEnter(Collider other)
{
    if (other.gameObject.CompareTag("Crown"))
    {
        Destroy(other.gameObject);
    }
}
}