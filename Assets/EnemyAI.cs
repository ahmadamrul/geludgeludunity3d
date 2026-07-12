using System;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public enum State
    {
        Idle,
        Chase,
        Attack,
        Hit
    }

    public State currentState = State.Idle;

    public LayerMask playerLayer;
    public Transform playerTransform;
    public float detectRadius = 5f;
    public float attackRadius = 2f;
    public float moveSpeed = 2f;
    public Animator anim;
    private Rigidbody rb;

    public float attackCooldown = 2f; // durasi cooldown attack
    private float lastAttackTime = 0f;

    [Header("Hit / Stagger Settings")]
    public float hitRecoveryTime = 0.5f; // berapa lama musuh berhenti setelah kena hit
    private float hitTimer = 0f;

    private EnemyManager enemyManager;

    // Flag untuk mengunci movement
    private bool movementLocked = false;
    public EnemySwordHitHandler swordHitHandler;

    private void Start()
    {
        if (anim == null)
            anim = GetComponent<Animator>();

        rb = GetComponent<Rigidbody>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody>();

        rb.constraints = RigidbodyConstraints.FreezeRotation; // supaya tidak jatuh miring

        if (enemyManager == null)
            enemyManager = GetComponent<EnemyManager>();
        if (swordHitHandler == null)
            swordHitHandler = GetComponentInChildren<EnemySwordHitHandler>();

        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;

    }

    private void Update()
    {
        switch (currentState)
        {
            case State.Idle:
                IdleState();
                break;
            case State.Chase:
                ChaseState();
                break;
            case State.Attack:
                AttackState();
                break;
            case State.Hit:
                HitState();
                break;
        }
    }

    void IdleState()
    {
        if (Vector3.Distance(transform.position, playerTransform.position) <= detectRadius)
        {
            currentState = State.Chase;
        }

        anim.SetFloat("Speed", 0f);
    }

    void ChaseState()
    {
        if (movementLocked) return; // 🚫 kalau movement terkunci, jangan jalan

        float distance = Vector3.Distance(transform.position, playerTransform.position);

        if (distance > detectRadius)
        {
            currentState = State.Idle;
            anim.SetFloat("Speed", 0f);
            return;
        }

        if (distance <= attackRadius)
        {
            currentState = State.Attack;
            anim.SetFloat("Speed", 0f);
            return;
        }

        // Gerak ke arah player
        Vector3 direction = (playerTransform.position - transform.position).normalized;
        transform.LookAt(new Vector3(playerTransform.position.x, transform.position.y, playerTransform.position.z));
        rb.MovePosition(transform.position + direction * moveSpeed * Time.deltaTime);
        anim.SetFloat("Speed", 0.5f);
    }

    void AttackState()
    {
        float distance = Vector3.Distance(transform.position, playerTransform.position);

        if (distance > attackRadius && !movementLocked) // hanya balik chase kalau tidak sedang attack
        {
            currentState = State.Chase;
            anim.SetFloat("Speed", 0f);
            return;
        }
        LookAtPlayerSmooth();
        // hanya serang kalau cooldown selesai
        if (Time.time - lastAttackTime >= attackCooldown && !movementLocked)
        {

            anim.SetTrigger("Attack1");
            lastAttackTime = Time.time;
        }

        anim.SetFloat("Speed", 0f);
    }
    // Rotasi smooth menghadap player
    public void LookAtPlayerSmooth()
    {
        Vector3 direction = (playerTransform.position - transform.position).normalized;
        direction.y = 0f; // jaga supaya tidak miring ke atas/bawah

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                10f * Time.deltaTime // makin besar makin cepat
            );
        }
    }

    void HitState()
    {
        swordHitHandler.SetCollOff();
        anim.SetFloat("Speed", 0f);

        hitTimer -= Time.deltaTime;
        if (hitTimer <= 0f)
        {
            // setelah recover, cek posisi player
            float distance = Vector3.Distance(transform.position, playerTransform.position);

            if (distance <= attackRadius)
                currentState = State.Attack;
            else if (distance <= detectRadius)
                currentState = State.Chase;
            else
                currentState = State.Idle;
        }
    }

    // dipanggil oleh EnemyManager saat musuh kena hit
    public void OnHit()
    {
        currentState = State.Hit;
        hitTimer = hitRecoveryTime;
        anim.SetTrigger("Hit");
        UnlockMovement(); // kalau kena hit, pastikan movement tidak terkunci
    }

    // 🔒 dipanggil lewat Animation Event saat mulai attack
    public void LockMovement()
    {
        movementLocked = true;
        rb.linearVelocity = Vector3.zero; // stop langsung
    }

    // 🔓 dipanggil lewat Animation Event saat akhir attack
    public void UnlockMovement()
    {
        movementLocked = false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectRadius);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }
}
