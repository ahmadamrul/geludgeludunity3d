using System.Collections;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int health = 100;
    public Animator anim;
    public float vitality;
    public float strength;
    public float intelligence;
    public bool isHit { get; private set; } = false;
    public float hitDuration = 0.2f;
    //public bool isInvulnerable = false;
    private float invulnerableUntil = -1f;
    private CharacterHandler characterHandler;
    private PlayerInputBattle playerInputBattle;
    void Awake()
    {
        if (anim == null)
        {
            anim = GetComponentInChildren<Animator>();
        }
        characterHandler = GetComponent<CharacterHandler>();
        playerInputBattle = GetComponent<PlayerInputBattle>();
    }
    public void TakeDamage(int damage, AttackType attackType)
    {
        if (isInvulnerable)
        {
            PerfectDodge();
            return;
        }
        if (isHit) return;

        if (playerInputBattle != null) playerInputBattle.CancelAttackState();
        characterHandler.isAttacking = false;
        characterHandler.LockMovement(false);

        isHit = true; // Set status kena hit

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
                //Knockback();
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
    private void PerfectDodge()
    {
        Debug.Log("PERFECT DODGE!");
        HitStopHandler.Instance.SlowMotion(0.2f, 0.4f);
        playerInputBattle.ActivateDodgeBuff(1.5f, 3f); // 3 detik damage +50%
    }

    private IEnumerator ResetHit()
    {
        yield return new WaitForSeconds(hitDuration);
        isHit = false;
    }
    private void Die()
    {
        Debug.Log("Enemy died");
        Destroy(gameObject);
    }
    public bool isInvulnerable => Time.time < invulnerableUntil;

    public void SetInvulnerable(float duration)
    {
        invulnerableUntil = Time.time + duration;
    }
}
