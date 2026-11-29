using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private float fireRate = 0.2f;

    private float nextFireTime;

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null || bulletPrefab == null || muzzlePoint == null) return;

        if (mouse.leftButton.isPressed && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Instantiate(bulletPrefab, muzzlePoint.position, muzzlePoint.rotation);
        }
    }
}