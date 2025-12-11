using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Enemy Settings")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;
    
    [Tooltip("Puntos que da este enemigo al morir")]
    [SerializeField] private int pointsValue = 50; 

    [Header("Combat")]
    [SerializeField] private float damage = 10f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackCooldown = 1f;

    [Header("Movement")]
    [SerializeField] private bool canMove = false;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float detectionRange = 10f;

    [Header("Visual Feedback")]
    [SerializeField] private Material damageMaterial;
    [SerializeField] private float damageFeedbackDuration = 0.1f;

    private Transform player;
    private float nextAttackTime = 0f;
    private Renderer enemyRenderer;
    private Material originalMaterial;
    private Animator animator; 

    void Start()
    {
        currentHealth = maxHealth;
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        enemyRenderer = GetComponent<Renderer>();
        animator = GetComponent<Animator>();

        if (animator != null)
        {
            animator.applyRootMotion = false;
        }

        if (enemyRenderer != null)
        {
            originalMaterial = enemyRenderer.material;
        }
    }

    void Update()
    {
        if (player == null || !canMove || currentHealth <= 0)
            return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectionRange && distanceToPlayer > attackRange)
        {
            Vector3 targetPosition = new Vector3(player.position.x, transform.position.y, player.position.z);
            
            Vector3 direction = (targetPosition - transform.position).normalized;
            
            transform.position += direction * moveSpeed * Time.deltaTime;

            if (animator != null) animator.SetBool("IsRunning", true);
        }
        else
        {
            if (animator != null) animator.SetBool("IsRunning", false);
        }

        if (distanceToPlayer <= attackRange && Time.time >= nextAttackTime)
        {
            if (animator != null) animator.SetTrigger("Attack");
            AttackPlayer();
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    void LateUpdate()
    {
        if (player == null || currentHealth <= 0) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectionRange)
        {
            Vector3 targetPosition = new Vector3(player.position.x, transform.position.y, player.position.z);
            transform.LookAt(targetPosition);
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        
        if (enemyRenderer != null && damageMaterial != null)
        {
            enemyRenderer.material = damageMaterial;
            Invoke(nameof(ResetMaterial), damageFeedbackDuration);
        }

        Debug.Log($"{gameObject.name} took {damage} damage. Health: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void ResetMaterial()
    {
        if (enemyRenderer != null && originalMaterial != null)
        {
            enemyRenderer.material = originalMaterial;
        }
    }

    void AttackPlayer()
    {
        if (player == null) return;

        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
        }
    }

    void Die()
    {
        if (UIManager.instance != null)
        {
            UIManager.instance.AddScore(pointsValue);
        }

        Debug.Log($"{gameObject.name} died!");
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        if (canMove)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);
        }
    }
}