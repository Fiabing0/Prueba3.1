using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;

    [Header("Regeneration")]
    [SerializeField] private bool canRegenerate = true;
    [SerializeField] private float regenRate = 5f;
    [SerializeField] private float regenDelay = 3f;
    
    private float timeSinceLastDamage = 0f;
    private UIManager uiManager;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        uiManager = FindObjectOfType<UIManager>();
        UpdateHealthUI();
    }

    void Update()
    {
        if (isDead)
            return;

        if (canRegenerate && currentHealth < maxHealth)
        {
            timeSinceLastDamage += Time.deltaTime;
            
            if (timeSinceLastDamage >= regenDelay)
            {
                currentHealth += regenRate * Time.deltaTime;
                currentHealth = Mathf.Min(currentHealth, maxHealth);
                UpdateHealthUI();
            }
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;
        timeSinceLastDamage = 0f;
        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (isDead)
            return;

        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);
        UpdateHealthUI();
    }

    void Die()
    {
        isDead = true;
        Debug.Log("Player died!");
        
        GetComponent<PlayerController>().enabled = false;
        GetComponentInChildren<WeaponController>().enabled = false;

        if (uiManager != null)
        {
            uiManager.ShowGameOver();
        }
    }

    void UpdateHealthUI()
    {
        if (uiManager != null)
        {
            uiManager.UpdateHealth(currentHealth, maxHealth);
        }
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }

    public float GetMaxHealth()
    {
        return maxHealth;
    }

    public bool IsDead()
    {
        return isDead;
    }
}
