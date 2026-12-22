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

    [Header("Ikuti bidang miring")]
    public bool ikutiBidangMiring = true;
    public float kecepatanMiring = 8f;     // seberapa cepat badan menyesuaikan kemiringan
    public float sudutMiringMaks = 40f;    // batas miring badan (derajat)

    private float yaw;                                  // arah hadap karakter (putar kiri-kanan)
    private Quaternion miring = Quaternion.identity;    // kemiringan badan mengikuti bidang
    private readonly RaycastHit[] rayHits = new RaycastHit[8];
    private Vector3 extentsAwal;                        // ukuran collider saat tegak (untuk ground check)
    private float pusatAwalY;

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

        // Pengaman: kalau kamera belum diisi di Inspector, pakai kamera utama
        if (playerCamera == null) playerCamera = Camera.main;

        // Ukuran collider saat tegak, dipakai ground check supaya stabil walau badan miring
        Bounds awal = col.bounds;
        extentsAwal = awal.extents;
        pusatAwalY = awal.center.y - transform.position.y;
        yaw = transform.eulerAngles.y;
        TimeScore.jumlahJatuh = 0;   // hitung jatuh mulai dari nol di setiap map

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
        if (Time.timeScale == 0f) return;   // sedang jeda (pause menu)

        if (Input.GetKeyDown(KeyCode.Space))
            jumpBufferCounter = jumpBufferTime;
        else
            jumpBufferCounter -= Time.deltaTime;

        // Jatuh dari arena -> balik ke garis start
        if (transform.position.y < fallLimitY)
        {
            TimeScore.jumlahJatuh++;
            Respawn();
        }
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
            TerapkanRotasi(false);
            return;
        }

        if (playerCamera == null)
        {
            playerCamera = Camera.main;
            if (playerCamera == null) return;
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
            float targetYaw = Quaternion.LookRotation(moveDirection).eulerAngles.y;
            yaw = Mathf.LerpAngle(yaw, targetYaw, rotationSpeed * Time.fixedDeltaTime);
        }
        TerapkanRotasi(isGrounded);   // hadap + miring mengikuti bidang

        // Lompat: langsung jalan begitu tombol ditekan (buffer + coyote time)
        if (jumpBufferCounter > 0f && coyoteCounter > 0f)
        {
            rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            if (animator != null) animator.SetTrigger("jumpTrigger");
            AudioManager.Lompat();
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

        // Pakai ukuran saat tegak, bukan col.bounds (bounds membesar kalau badan miring)
        Vector3 pusat = transform.position + new Vector3(0f, pusatAwalY, 0f);
        float radius = Mathf.Min(extentsAwal.x, extentsAwal.z) * 0.9f;
        float distance = extentsAwal.y - radius + groundCheckDistance;

        int count = Physics.SphereCastNonAlloc(
            pusat, radius, Vector3.down, groundHits, distance,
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

    // Menggabungkan arah hadap (yaw) dengan kemiringan badan mengikuti permukaan yang diinjak
    void TerapkanRotasi(bool menapak)
    {
        Quaternion tujuan = Quaternion.identity;

        if (ikutiBidangMiring && menapak)
        {
            Vector3 n = AmbilNormalTanah();
            float sudut = Vector3.Angle(Vector3.up, n);
            if (sudut > sudutMiringMaks)
                n = Vector3.Slerp(Vector3.up, n, sudutMiringMaks / sudut);
            tujuan = Quaternion.FromToRotation(Vector3.up, n);
        }

        // Halus, supaya tidak "patah" saat pindah dari bidang miring ke datar
        miring = Quaternion.Slerp(miring, tujuan, kecepatanMiring * Time.fixedDeltaTime);
        rb.MoveRotation(miring * Quaternion.Euler(0f, yaw, 0f));
    }

    // Arah tegak lurus permukaan tepat di bawah karakter
    Vector3 AmbilNormalTanah()
    {
        Vector3 asal = transform.position + Vector3.up * 0.5f;
        int jumlah = Physics.RaycastNonAlloc(asal, Vector3.down, rayHits, 2f, ~0, QueryTriggerInteraction.Ignore);

        float terdekat = float.MaxValue;
        Vector3 normal = Vector3.up;
        for (int i = 0; i < jumlah; i++)
        {
            if (rayHits[i].collider.attachedRigidbody == rb) continue;   // abaikan badan sendiri
            if (rayHits[i].distance < terdekat)
            {
                terdekat = rayHits[i].distance;
                normal = rayHits[i].normal;
            }
        }
        return normal;
    }

    void Respawn()
    {
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.position = spawnPosition;
        rb.rotation = spawnRotation;
        transform.SetPositionAndRotation(spawnPosition, spawnRotation);
        yaw = spawnRotation.eulerAngles.y;
        miring = Quaternion.identity;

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
            AudioManager.Menang();

            // Catat map yang baru selesai (dipakai tombol Retry dan NEXT di ScoreMenu)
            string sceneSekarang = SceneManager.GetActiveScene().name;
            TimeScore.levelSelesai = sceneSekarang;

            // Simpan waktu map ini
            TimeScore ts = FindObjectOfType<TimeScore>();
            if (ts != null) ts.Selesai();
            else TimeScore.TanpaWaktu();     // map ini belum punya timer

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
        AudioManager.Pantul();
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