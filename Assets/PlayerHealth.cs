using TMPro;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public string Scene;
    public TextMeshProUGUI text;

    private int currentHealth;
    void Start()
    {
        currentHealth = maxHealth;
        text.text = "Health: " + currentHealth;
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;

        Debug.Log("Player health: " + currentHealth);
        text.SetText("Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Player died!");
        SceneManager.LoadScene(Scene, LoadSceneMode.Single);
    }

}