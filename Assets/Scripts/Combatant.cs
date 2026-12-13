using UnityEngine;

public enum Team { Blue, Red }

public class Combatant : MonoBehaviour
{
    public Team team;
    public float maxHealth = 420f;
    public float health = 420f;
    public float attackDamage = 48f;
    public float attackRange = 2.2f;
    public float attackCooldown = 0.9f;
    public float moveSpeed = 3.8f;
    public bool isStructure;
    public bool isHero;
    public float nextAttack;
    public bool IsAlive => health > 0f;

    public void TakeDamage(float amount)
    {
        if (!IsAlive) return;
        health = Mathf.Max(0, health - amount);
        if (health <= 0) Die();
    }

    public void Heal(float amount) { if (IsAlive) health = Mathf.Min(maxHealth, health + amount); }

    void Die()
    {
        if (isStructure && GameManager.Instance != null) GameManager.Instance.StructureDestroyed(team);
        if (!isStructure) Destroy(gameObject, 0.15f);
    }

    public bool TryAttack(Combatant target)
    {
        if (target == null || !target.IsAlive || target.team == team || Time.time < nextAttack) return false;
        if (Vector3.Distance(transform.position, target.transform.position) > attackRange) return false;
        nextAttack = Time.time + attackCooldown;
        target.TakeDamage(attackDamage);
        return true;
    }
}
