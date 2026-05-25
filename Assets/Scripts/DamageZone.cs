using UnityEngine;

public class DamageZone : MonoBehaviour
{
    [Header("Damage")]
    public int damage = 25;
    public bool instantKill = false;

    [Header("Settings")]
    public bool damageOverTime = false;
    public float damageInterval = 1f;

    private float damageTimer;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("DamageZone trigger enter: " + other.name);

        TryDamage(other);
        damageTimer = damageInterval;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!damageOverTime)
            return;

        damageTimer -= Time.deltaTime;

        if (damageTimer > 0f)
            return;

        TryDamage(other);
        damageTimer = damageInterval;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("DamageZone collision enter: " + collision.gameObject.name);

        TryDamage(collision.collider);
    }

    private void TryDamage(Collider2D other)
    {
        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null)
            playerHealth = other.GetComponentInChildren<PlayerHealth>();

        if (playerHealth == null)
        {
            Debug.Log("PlayerHealth bulunamadı: " + other.name);
            return;
        }

        Debug.Log("Player damage yedi: " + damage);

        if (instantKill)
            playerHealth.TakeHazardDamage(9999);
        else
            playerHealth.TakeHazardDamage(damage);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        damageTimer = 0f;
    }
}