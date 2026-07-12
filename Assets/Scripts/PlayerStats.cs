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

    private CharacterHandler characterHandler;
    void Awake()
    {
        if (anim == null)
        {
            anim = GetComponentInChildren<Animator>();
        }
        characterHandler = GetComponent<CharacterHandler>();
    }
    public void TakeDamage(int damage, AttackType attackType)
    {
        characterHandler.isAttacking = false;
        characterHandler.LockMovement(true);
        if (isHit) return; // Jangan stack kena hit terus menerus

        isHit = true; // Set status kena hit

        switch (attackType)
        {
            case AttackType.combo1:
                health -= damage;
                anim.SetTrigger("Hit1");
                break;
            case AttackType.combo2:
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
}
