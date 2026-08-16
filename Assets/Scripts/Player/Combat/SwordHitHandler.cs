using UnityEngine;

public class SwordHitHandler : MonoBehaviour
{
    public AttackType attackType;
    public BoxCollider coll;
    public BoxCollider bigCollider;
    private PlayerInputBattle pib;
    [Header("Damage per Combo")]
    [SerializeField] private int damageCombo1 = 8;
    [SerializeField] private int damageCombo2 = 10;
    [SerializeField] private int damageCombo3 = 12;
    [SerializeField] private int damageCombo4 = 20;
    //[SerializeField] private int damageCombo5 = 25;

    int GetDamage(AttackType type)
    {
        switch (type)
        {
            case AttackType.combo1: return damageCombo1;
            case AttackType.combo2: return damageCombo2;
            case AttackType.combo3: return damageCombo3;
            case AttackType.combo4: return damageCombo4;
            default: return damageCombo1;
        }
    }
    private void Awake()
    {
        coll = GetComponent<BoxCollider>(); // Pastikan collider diatur sebagai trigger 
        if (coll != null)
        {
            //coll.isTrigger = true;
        }
        pib = GetComponentInParent<PlayerInputBattle>();
    }

    public void SetCollOn()
    {
        coll.enabled = true;
    }
    public void SetCollOff()
    {
        coll.enabled = false;
    }

    public void SetBigCollOn()
    {
        bigCollider.enabled = true;
    }
    public void SetBigCollOff()
    {
        bigCollider.enabled = false;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyManager enemy = other.GetComponent<EnemyManager>();
            if (enemy != null)
            {
                int finalDamage = Mathf.RoundToInt(GetDamage(attackType) * (pib != null ? pib.damageMultiplier : 1f));
                enemy.TakeDamage(finalDamage, attackType);
                if (HitStopHandler.Instance != null)
                    HitStopHandler.Instance.Stop(attackType);
            }
        }
        //Debug.Log($"Hit Enemy with {attackType} for {GetDamage(attackType)} damage.");
    }
}
