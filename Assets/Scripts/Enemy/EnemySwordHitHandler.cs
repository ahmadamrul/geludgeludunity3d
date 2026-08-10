using UnityEngine;

public class EnemySwordHitHandler : MonoBehaviour
{
    public AttackType attackType;
    public BoxCollider coll;
    public BoxCollider bigCollider;
    private void Awake()
    {
        coll = GetComponent<BoxCollider>(); // Pastikan collider diatur sebagai trigger 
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
        if (other.CompareTag("Player"))
        {
            PlayerStats player = other.GetComponent<PlayerStats>();
            if (player != null)
            {
                player.TakeDamage(10, AttackType.combo1); // Contoh memberi kerusakan sebesar 10 dengan jenis serangan }
            }
        }
    }
}
