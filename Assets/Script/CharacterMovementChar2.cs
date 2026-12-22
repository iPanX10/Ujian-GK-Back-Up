using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CharacterMovementChar2 : MonoBehaviour
{
    Rigidbody rb;
    Collider col;
    Animator animator;
    public Camera playerCamera; // Referensi ke kamera pemain
    public float moveSpeed = 5f;
    public float jumpForce = 120f;
    public float rotationSpeed = 10f; // Kecepatan rotasi karakter
    public float knockbackForce = 200f; // Kekuatan pantulan (sesuaikan jika Mass = 20)

    [Header("Lompat (biar responsif)")]
    public float coyoteTime = 0.12f;      // masih boleh lompat sesaat setelah lepas dari lantai
    public float jumpBufferTime = 0.12f;  // tombol Space yang ditekan sedikit sebelum mendarat tetap dihitung
    public float fallMultiplier = 1.5f;   // gravitasi ekstra saat jatuh, biar tidak "melayang"
    public float groundCheckDistance = 0.15f;

    [Header("Respawn")]
    public Transform startPoint;          // Empty object di garis start (kosongkan = pakai posisi awal karakter)
    public float fallLimitY = -10f;       // di bawah titik terendah arena

    private bool isGrounded = false;
    private bool isKnockedBack = false;   // true selama terpental, sampai karakter mendarat lagi
    private float knockbackTimer = 0f; // Jeda kontrol saat terpental
    private float coyoteCounter = 0f;
    private float jumpBufferCounter = 0f;

    private Vector3 spawnPosition;
    private Quaternion spawnRotation;
    private readonly RaycastHit[] groundHits = new RaycastHit[8];
    private Collider pijakan;             // collider yang sedang diinjak

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        animator = GetComponent<Animator>();

        if (startPoint != null)
        {
            spawnPosition = startPoint.position;
            spawnRotation = startPoint.rotation;
        }
        else
        {
            spawnPosition = transform.position;
            spawnRotation = transform.rotation;
        }
    }

    // Input dibaca di Update supaya tidak ada tombol yang kelewat
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            jumpBufferCounter = jumpBufferTime;
        else
            jumpBufferCounter -= Time.deltaTime;

        // Jatuh dari arena -> balik ke garis start
        if (transform.position.y < fallLimitY)
            Respawn();
    }

    void FixedUpdate()
    {
        isGrounded = CheckGrounded();
        coyoteCounter = isGrounded ? coyoteTime : coyoteCounter - Time.fixedDeltaTime;

        // Sedang terpental: kontrol dikunci sampai mendarat lagi
        if (isKnockedBack)
        {
            knockbackTimer -= Time.fixedDeltaTime;
            if (knockbackTimer <= 0f && isGrounded) isKnockedBack = false;
            if (knockbackTimer < -2f) isKnockedBack = false; // pengaman supaya tidak terkunci selamanya

            if (animator != null)
            {
                animator.SetBool("isMoving", false);
                animator.SetBool("isGround", isGrounded);
            }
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

        // Kalau berdiri di puteran, ikut terbawa arusnya
        if (isGrounded && pijakan != null)
        {
            PiringanPutar piringan = pijakan.GetComponentInParent<PiringanPutar>();
            if (piringan != null)
            {
                Vector3 arus = piringan.KecepatanDiTitik(pijakan.attachedRigidbody, rb.position);
                targetVelocity.x += arus.x;
                targetVelocity.z += arus.z;
            }
        }
        rb.velocity = targetVelocity;

        // Rotasi karakter menghadap arah gerak (hanya jika bergerak)
        if (moveDirection.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));
        }

        // Lompat: langsung jalan begitu tombol ditekan (buffer + coyote time)
        if (jumpBufferCounter > 0f && coyoteCounter > 0f)
        {
            rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            if (animator != null) animator.SetTrigger("jumpTrigger");
            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
            isGrounded = false;
        }

        // Gravitasi ekstra saat jatuh biar lompat terasa tegas
        if (rb.velocity.y < 0f)
            rb.velocity += Vector3.up * Physics.gravity.y * (fallMultiplier - 1f) * Time.fixedDeltaTime;

        bool isMoving = moveX != 0 || moveZ != 0;
        if (animator != null)
        {
            animator.SetBool("isMoving", isMoving);
            animator.SetBool("isGround", isGrounded); // parameter ini ada di Animator tapi sebelumnya tidak pernah diisi
        }
    }

    bool CheckGrounded()
    {
        // Sedang naik = belum dianggap menapak
        if (rb.velocity.y > 0.1f) return false;

        Bounds b = col.bounds;
        float radius = Mathf.Min(b.extents.x, b.extents.z) * 0.9f;
        float distance = b.extents.y - radius + groundCheckDistance;

        int count = Physics.SphereCastNonAlloc(
            b.center, radius, Vector3.down, groundHits, distance,
            ~0, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < count; i++)
        {
            if (groundHits[i].collider.attachedRigidbody != rb)
            {
                pijakan = groundHits[i].collider;
                return true;
            }
        }
        return false;
    }

    void Respawn()
    {
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.position = spawnPosition;
        rb.rotation = spawnRotation;
        transform.SetPositionAndRotation(spawnPosition, spawnRotation);

        knockbackTimer = 0f;
        isKnockedBack = false;
        jumpBufferCounter = 0f;
        coyoteCounter = 0f;
    }

    void OnCollisionEnter(Collision collision)
    {
        // Pantulan jika rintangan pakai Collider padat (Is Trigger mati)
        if (collision.gameObject.CompareTag("Rintangan"))
        {
            Terpental(collision.contacts[0].point);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Crown"))
        {
            Destroy(other.gameObject);

            // Catat map yang baru selesai (dipakai tombol Retry dan NEXT di ScoreMenu)
            string sceneSekarang = SceneManager.GetActiveScene().name;
            TimeScore.levelSelesai = sceneSekarang;

            // Simpan waktu map ini
            TimeScore ts = FindObjectOfType<TimeScore>();
            if (ts != null) ts.Selesai();
            else TimeScore.waktuAkhir = 0;   // map ini belum punya timer

            // Setiap map punya scene skor sendiri
            string sceneSkor = "ScoreMenu";   // map 1
            if (sceneSekarang == "GamePlay2" || sceneSekarang == "GamePlay 2 Char2")
                sceneSkor = "ScoreMenu 2";    // map 2
            else if (sceneSekarang == "GamePlay 3" || sceneSekarang == "GamePlay 3 Char2")
                sceneSkor = "ScoreMenu 3";    // map 3
            SceneManager.LoadScene(sceneSkor);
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

        knockbackTimer = 0.25f; // Waktu minimal kontrol terkunci
        isKnockedBack = true;   // kontrol tetap terkunci sampai mendarat
        isGrounded = false;
    }
}
