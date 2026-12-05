using UnityEngine;

public class RotasiHalangan : MonoBehaviour
{
    public float kecepatanPutar = 100f;
    public Vector3 arahPutar = new Vector3(0, 0, 1); 
    void Update()
    {
        transform.Rotate(arahPutar * kecepatanPutar * Time.deltaTime);
    }
}