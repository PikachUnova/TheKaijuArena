using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public CharacterStats stats;
    public int currentHealth;

    private Animator animator;
    public EnemyHealthBar healthBar;
    [SerializeField] private ParticleSystem deathEffect;

    private bool isInvulnerable = false;

    void Start()
    {
        currentHealth = stats.maxHealth;
        healthBar.SetMaxHealth(currentHealth);
        animator = GetComponent<Animator>();
    }

    public void TakeDamage(int damage)
    {
        if (isInvulnerable) return;

        currentHealth -= damage;
        healthBar.SetHealth(currentHealth);

        if (currentHealth <= 0)
            Faint();
        else
            animator.Play("Hurt");
    }

    public void Faint()
    {
        EnemyAI victim = gameObject.GetComponent<EnemyAI>();
        if (victim.IsFrozen())
            victim.Unfreeze();
        
        victim.OnDeath();
        animator.Play("Death");

        if (EnemySpawner.Instance != null)
            EnemySpawner.Instance.DecrementEnemy();

        Destroy(this.gameObject, 3.0f);
    }

    public void SetInvulnerable(bool value)
    {
        isInvulnerable = value;
    }

    public bool CheckCurrentHealth()
    {
        return currentHealth <= 0;
    }

    private void OnDestroy()
    {
        if (deathEffect != null)
        {
            Instantiate(deathEffect, transform.position, transform.rotation);
        }
    }

}
