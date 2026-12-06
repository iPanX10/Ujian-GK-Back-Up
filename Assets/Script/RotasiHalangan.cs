using UnityEngine;

public class RotasiHalangan : MonoBehaviour
{
    public float kecepatanPutar = 100f;
    public Vector3 arahPutar = new Vector3(0, 0, 1);

    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        Quaternion putar = Quaternion.Euler(arahPutar * kecepatanPutar * Time.fixedDeltaTime);
        if (rb != null)
            rb.MoveRotation(rb.rotation * putar);
        else
            transform.Rotate(arahPutar * kecepatanPutar * Time.fixedDeltaTime);
    }
}