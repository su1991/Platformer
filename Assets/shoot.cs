using UnityEngine;

public class Shooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 0.2f;
    public float firePointDistance = 0.5f;


    private float nextFireTime;
    private Vector2 lastDir = Vector2.right;

    private float facing = 1f; 

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        if (x != 0)
            facing = Mathf.Sign(x);

       
        firePoint.localPosition = new Vector3(
            facing * firePointDistance,
            firePoint.localPosition.y,
            0f);

        if (Input.GetKey(KeyCode.F) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;

            float angle = facing > 0 ? 0f : 180f;
            Instantiate(bulletPrefab, firePoint.position, Quaternion.Euler(0, 0, angle));
        }
    }
}