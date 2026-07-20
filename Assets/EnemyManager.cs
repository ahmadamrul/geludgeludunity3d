using System.Collections;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public int health = 100;
    public Animator anim;
    private Rigidbody rb;
    [SerializeField] float knockbackForce;
    public bool isHit { get; private set; } = false;
    public EnemySwordHitHandler enemySwordHitHandler;
    public EnemyAI enemyAI;
    public Transform playerTransform;
    public float hitDuration = 0.2f;
    private void Awake()
    {
        enemyAI = GetComponent<EnemyAI>();
        if (anim == null)
        {
            anim = GetComponent<Animator>();
        }
        rb = GetComponent<Rigidbody>(); if (rb == null) { rb = gameObject.AddComponent<Rigidbody>(); }

        rb.isKinematic = false;
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }
    public void LookAtPlayerInstant()
    {
        if (playerTransform == null) return; // biar aman dari null

        Vector3 direction = (playerTransform.position - transform.position).normalized;
        direction.y = 0f; // tetap jaga supaya tidak miring ke atas/bawah

        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    public void TakeDamage(int damage, AttackType attackType)
    {
        Debug.Log("EnemyAI playerTransform = " + playerTransform, playerTransform);
        if (isHit) return; // Jangan stack kena hit terus menerus
        LookAtPlayerInstant(); // 🔄 Rotasi menghadap player saat kena hit
        isHit = true; // Set status kena hit
        enemyAI.UnlockMovement(); // 🔓 Buka kunci movement saat kena hit
        switch (attackType)
        {
            case AttackType.combo1:
                health -= damage;
                anim.SetTrigger("Hit1");
                break;
            case AttackType.combo2:
                health -= damage;
                anim.SetTrigger("Hit2");
                break;
            case AttackType.combo3:
                health -= damage;
                anim.SetTrigger("Hit1");
                break;
            case AttackType.combo4:
                health -= damage;
                anim.SetTrigger("Hit3");
                Knockback();
                break;
        }
        if (health <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(ResetHit());
        }
    }

    private IEnumerator ResetHit()
    {
        yield return new WaitForSeconds(hitDuration);
        isHit = false;
    }
    private void Knockback()
    {
        Vector3 knockbackDirection = -transform.forward;
        rb.AddForce(knockbackDirection * knockbackForce);
    }
    private void Die()
    {
        Debug.Log("Enemy died");
        Destroy(gameObject);
    }
    public void EnableCollChild()
    {
        if (enemySwordHitHandler != null)
        {
            enemySwordHitHandler.SetCollOn();
        }
    }

    public void DisableCollChild()
    {
        if (enemySwordHitHandler != null)
        {
            enemySwordHitHandler.SetCollOff();
        }
    }
}
