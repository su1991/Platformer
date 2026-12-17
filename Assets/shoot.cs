using UnityEngine;

public class Shooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 0.2f;
    public float firePointDistance = 0.5f;  


    private float nextFireTime;
    private Vector2 lastDir = Vector2.right; 

    void Update()
    {
       
        Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (input != Vector2.zero)
            lastDir = input.normalized;

       
        firePoint.localPosition = lastDir * firePointDistance;

        if (Input.GetKey(KeyCode.Space) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;

            float angle = Mathf.Atan2(lastDir.y, lastDir.x) * Mathf.Rad2Deg;
            Instantiate(bulletPrefab, firePoint.position, Quaternion.Euler(0, 0, angle));
        }
    }
}