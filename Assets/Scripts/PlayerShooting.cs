using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform enemy;
    public float bulletSpeed = 10f;

    void Update()
    {
        if (Keyboard.current == null || enemy == null) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Vector2 direction = (enemy.position - transform.position).normalized;
            Vector3 spawnPos = transform.position + (Vector3)(direction * 0.8f);

            GameObject bullet = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);
            bullet.GetComponent<Rigidbody2D>().linearVelocity = direction * bulletSpeed;
        }
    }
}
