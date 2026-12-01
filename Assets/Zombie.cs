using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class Zombie : MonoBehaviour
{
    private bool isDead = false;
    public NavMeshAgent zombie;
    public Transform player;
    public int health;
    public string scene;
    public AudioSource deathsource;
    public AudioClip deathsound;
    public int damage = 10;
    public float attackRange = 1.5f; 
    public float attackCooldown = 1f; 
    public GameObject crosshairHit;
    private Coroutine hitCoroutine;
    private float nextAttackTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        if (player == null) return;
        deathsource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
        void Update()
    {
        if (isDead) return;
        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer > attackRange)
        {
            zombie.isStopped = false;
            zombie.SetDestination(player.position);
        }
        else
        {
            zombie.isStopped = true;
        }

        if (distanceToPlayer <= attackRange && Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;
            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();

            Debug.Log("Player found: " + player.name);
            Debug.Log("PlayerHealth component: " + playerHealth);

            if (playerHealth != null)
            {
                Debug.Log("Attacking player!");
                playerHealth.TakeDamage(damage);
            }
        }
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead) return;

        health -= damageAmount;

        crosshairHit.SetActive(true);

        if (hitCoroutine != null)
        {
            StopCoroutine(hitCoroutine);
        }

        hitCoroutine = StartCoroutine(enemyIsHit());

        Debug.Log("Enemy health: " + health);

        if (health <= 0)
        {
            isDead = true;
            deathsource.PlayOneShot(deathsound);
            Debug.Log("Enemy has started dying!");

            zombie.isStopped = true;
       

            StartCoroutine(Die());
        }
    }

    private IEnumerator Die()
    {
    
        yield return new WaitForSeconds(1f);

        int enemiesLeft = GameObject.FindGameObjectsWithTag("Enemy").Length;

        Debug.Log("Enemies left before destroy: " + enemiesLeft);

        if (enemiesLeft <= 1) // only this zombie remains
        {
            transition();
        }

        Destroy(gameObject);
    
    }

      private IEnumerator enemyIsHit()
    {
        Debug.Log("Coroutine started");
        yield return new WaitForSeconds(0.2f);
        Debug.Log("Coroutine ended");
        crosshairHit.SetActive(false);

        hitCoroutine = null;
    
    }

        public void transition()
    {
        Debug.Log("Loading Winner scene");
        SceneManager.LoadScene("Winner", LoadSceneMode.Single);
    }

}
    

