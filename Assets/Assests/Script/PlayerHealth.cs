using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    public float maxHealth = 100f;
    public float currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        UnityEngine.Debug.Log($"Player took {amount} damage. Current HP: {currentHealth}");

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        UnityEngine.Debug.Log("Player died!");
        currentHealth = 0f;
        SceneManager.LoadScene("EndGameScene");
    }
}
