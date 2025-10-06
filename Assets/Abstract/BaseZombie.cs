using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public abstract class BaseZombie : MonoBehaviour, IZombie
{
    // Health Settings
    [SerializeField] protected float maxHealth = 50f;
    protected float currentHealth;

    // Movement Settings
    [SerializeField] protected float moveSpeed = 1f;

    // Attack Settings
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float attackRate = 1f;
    [SerializeField] private float attackRange = 0.5f;
    [SerializeField] private LayerMask towerLayer;

    private ITower targetTower;
    private float nextAttackTime = 0f;
    private bool isAttacking = false;

    public float MoveSpeed => moveSpeed;
    public float AttackDamage => attackDamage;
    public float AttackRange => attackRange;
    public float MaxHealth => maxHealth;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    void Update()
    {
        if (isAttacking)
        {
            if (targetTower != null && targetTower.CurrentHealth > 0)
            {
                Attack(targetTower);
            }
            else
            {
                isAttacking = false;
                targetTower = null;
            }
        }
        else
        {
            Move();
            CheckForTowers();
        }
    }

    public void Move()
    {
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;
    }

    private void CheckForTowers()
    {
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            Vector2.left,
            attackRange,
            towerLayer
        );

        if (hit.collider != null)
        {
            print("plant detected");
            targetTower = hit.collider.GetComponent<ITower>();
            if (targetTower != null && targetTower.IsPlaced)
            {
                print("plant detected and is placed");
                isAttacking = true;
            }
        }
    }

    public void Attack(ITower target)
    {
        if (Time.time >= nextAttackTime)
        {
            target.TakeDamage(attackDamage);
            nextAttackTime = Time.time + attackRate;
            OnAttack();
        }
    }
    
    protected virtual void OnAttack()
    {
        // Optional: Override in derived classes for attack effects
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        OnDamaged(damage);

        if (currentHealth <= 0)
        {
            OnDeath();
        }
    }

    protected virtual void OnDamaged(float damage)
    {
        // Optional: Override in derived classes for damage effects
    }

    public void ApplyStatusEffect(ElementType element, float duration)
    {
        switch (element)
        {
            case ElementType.Fire:
                StartCoroutine(BurnOverTime(duration));
                break;
            case ElementType.Ice:
                StartCoroutine(SlowOverTime(duration));
                break;
        }
    }

    private System.Collections.IEnumerator BurnOverTime(float duration)
    {
        float elapsed = 0f;
        float burnDamagePerSecond = 5f;

        while (elapsed < duration)
        {
            TakeDamage(burnDamagePerSecond * Time.deltaTime);
            elapsed += Time.deltaTime;
            yield return null;
        }
    }

    private System.Collections.IEnumerator SlowOverTime(float duration)
    {
        float originalSpeed = moveSpeed;
        moveSpeed *= 0.5f; // 50% slow

        yield return new WaitForSeconds(duration);

        moveSpeed = originalSpeed;
    }

    private void OnDeath()
    {
        Destroy(gameObject);
    }

    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.left * attackRange);
    }
}
