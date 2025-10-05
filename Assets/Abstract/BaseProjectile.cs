using System.Collections.Generic;
using UnityEngine;

public abstract class BaseProjectile : MonoBehaviour, IProjectile
{
    // Projectile Settings
    [SerializeField] protected float baseDamage = 10f;
    [SerializeField] protected float speed = 5f;
    protected List<ElementType> activeElements = new List<ElementType>();
    protected Rigidbody2D rb;
    protected Vector2 velocity;
    private Vector3 spawnPosition;

    // IProjectile properties
    public float BaseDamage
    {
        get => baseDamage;
        set => baseDamage = value;
    }

    // Boundary Settings
    [SerializeField] protected float maxDistanceFromOrigin = 20f;

    public List<ElementType> ActiveElements => activeElements;

    public Vector2 Velocity
    {
        get => velocity;
        set
        {
            velocity = value;
            if (rb != null) rb.linearVelocity = velocity;
        }
    }

    public GameObject GameObject => gameObject;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spawnPosition = transform.position;
    }

    protected virtual void Update()
    {
        // Check if projectile has traveled too far
        if (Vector3.Distance(spawnPosition, transform.position) > maxDistanceFromOrigin)
        {
            Destroy(gameObject);
        }
    }

    protected virtual void Start()
    {
        if (rb != null) rb.linearVelocity = velocity;
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        // Check for element sources
        IElementSource source = other.GetComponent<IElementSource>();
        if (source != null && source.CanAffectProjectiles())
        {
            ApplyElement(source.GetElementType());
            return;
        }

        // Check for projectile consumers
        IProjectileConsumer consumer = other.GetComponent<IProjectileConsumer>();
        if (consumer != null)
        {
            consumer.ConsumeProjectile(this);
            Destroy(gameObject);
            return;
        }

        // Check for damageable targets
        IDamageable target = other.GetComponent<IDamageable>();
        if (target != null)
        {
            DealDamage(target);
        }
    }

    public virtual void ApplyElement(ElementType element)
    {
        if (!activeElements.Contains(element))
        {
            activeElements.Add(element);
            UpdateVisuals();
        }
    }

    public abstract void DealDamage(IDamageable target);

    public virtual void UpdateVisuals()
    {
        // Override in subclasses to change sprite/particles based on elements
    }

    protected virtual float GetElementMultiplier(ElementType element, IDamageable target)
    {
        // Override in subclasses for specific element interactions
        return 1.0f;
    }
}
