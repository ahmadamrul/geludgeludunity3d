using UnityEngine;

public class SwordHitHandler : MonoBehaviour
{
    public AttackType attackType;
    public BoxCollider coll;
    public BoxCollider bigCollider;
    private void Awake()
    {
        coll = GetComponent<BoxCollider>(); // Pastikan collider diatur sebagai trigger 
        if (coll != null)
        {
            //coll.isTrigger = true;
        }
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
                enemy.TakeDamage(10, attackType); // Contoh memberi kerusakan sebesar 10 dengan jenis serangan }
            }
        }
    }
}
