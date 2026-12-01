
using JetBrains.Annotations;
using UnityEngine;

public class enemy : MonoBehaviour
{
    public int health = 100;


    public GameObject bulletPrefab;
    public Transform shootingPoint;
    public float fireRate = 1f;


    public Collider detectionCollider;

    private Transform player;
    private bool playerInRange = false;

    private float shootTimer = 0f;

    void Update()
    {
        if (playerInRange && player != null)
        {
            shootTimer -= Time.deltaTime;

            if (shootTimer <= 0f)
            {
                ShootAtPlayer();
                shootTimer = fireRate;
            }
        }
    }

    // Detect when player enters detection range
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player = other.transform;
            playerInRange = true;
        }
    }

    // Detect when player leaves detection range
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            player = null;
        }
    }

    // Shoot towards player
    void ShootAtPlayer()
    {
        Vector3 direction =
            (player.position - shootingPoint.position).normalized;

        GameObject bullet = Instantiate(
            bulletPrefab,
            shootingPoint.position,
            Quaternion.LookRotation(direction)
        );

        Rigidbody bulletRb = bullet.GetComponent<Rigidbody>();

        bulletRb.linearVelocity = direction * 15f;
    }

    // Take damage from player
    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
